using System.Net;
using System.Net.Http.Json;
using Domain.AuctionLots;
using Microsoft.EntityFrameworkCore;
using Shouldly;
using Tests.Common;
using Tests.Data;
using Xunit;

namespace Api.Tests.Integration;

[Collection(CopartCollection.Name)]
public sealed class ApiIntegrationTests(CopartWebApplicationFactory factory) : IntegrationTest(factory)
{
    [Fact]
    public async Task Create_category_persists_and_duplicate_returns_conflict()
    {
        var created = await Client.PostAsJsonAsync("/vehicle-categories", new { name = "SUV" });
        created.StatusCode.ShouldBe(HttpStatusCode.Created);
        var category = await created.Content.ReadFromJsonAsync<CategoryDto>();
        category.ShouldNotBeNull();
        (await InDb(db => db.VehicleCategories.AnyAsync(x => x.Id == new Domain.VehicleCategories.VehicleCategoryId(category.Id)))).ShouldBeTrue();
        (await Client.PostAsJsonAsync("/vehicle-categories", new { name = "SUV" })).StatusCode.ShouldBe(HttpStatusCode.Conflict);
    }

    [Fact]
    public async Task Category_validation_lookup_and_unknown_lookup_return_expected_statuses()
    {
        (await Client.PostAsJsonAsync("/vehicle-categories", new { name = "" })).StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        var category = await SeedCategory();
        (await Client.GetAsync($"/vehicle-categories/{category.Id.Value}")).StatusCode.ShouldBe(HttpStatusCode.OK);
        (await Client.GetAsync($"/vehicle-categories/{Guid.NewGuid()}")).StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task List_lots_includes_assigned_categories()
    {
        var category = await SeedCategory();
        var lot = CopartData.Lot();
        lot.SyncCategories([category.Id]);
        await InDb(async db => { db.AuctionLots.Add(lot); await db.SaveChangesAsync(); return 0; });
        var list = await Client.GetFromJsonAsync<List<LotListDto>>("/lots");
        list.ShouldNotBeNull();
        list.Single().Categories.Single().Name.ShouldBe(category.Name);
    }

    [Fact]
    public async Task Create_lot_persists_links_attributes_and_notification()
    {
        var category = await SeedCategory();
        var response = await Client.PostAsJsonAsync("/lots", LotRequest(category.Id.Value));
        response.StatusCode.ShouldBe(HttpStatusCode.Created);
        var lot = await response.Content.ReadFromJsonAsync<LotDto>();
        lot.ShouldNotBeNull();
        await InDb(async db =>
        {
            var stored = await db.AuctionLots.Include(x => x.Categories).SingleAsync(x => x.Id == new AuctionLotId(lot.Id));
            stored.Categories.Count.ShouldBe(1);
            stored.Attributes.Make.ShouldBe("Toyota");
            return 0;
        });
        Factory.Notifications.SentLots.ShouldContain(x => x.Value == lot.Id);
    }

    [Fact]
    public async Task Create_lot_reports_unknown_category_duplicate_and_invalid_data()
    {
        var category = await SeedCategory();
        (await Client.PostAsJsonAsync("/lots", LotRequest(Guid.NewGuid()))).StatusCode.ShouldBe(HttpStatusCode.NotFound);
        (await Client.PostAsJsonAsync("/lots", LotRequest(category.Id.Value, "Same title"))).StatusCode.ShouldBe(HttpStatusCode.Created);
        (await Client.PostAsJsonAsync("/lots", LotRequest(category.Id.Value, "Same title"))).StatusCode.ShouldBe(HttpStatusCode.Conflict);
        (await Client.PostAsJsonAsync("/lots", new { title = "x", description = "x", categoryIds = Array.Empty<Guid>() })).StatusCode.ShouldBe(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Update_lot_resynchronizes_links_and_rolls_back_on_unknown_category()
    {
        var oldCategory = await SeedCategory("SUV");
        var newCategory = await SeedCategory("Sedan");
        var lot = CopartData.Lot();
        lot.SyncCategories([oldCategory.Id]);
        await InDb(async db => { db.AuctionLots.Add(lot); await db.SaveChangesAsync(); return 0; });
        var updated = await Client.PutAsJsonAsync("/lots", new
        {
            id = lot.Id.Value, title = "Updated lot", description = "Updated description for the Copart lot.",
            categoryIds = new[] { newCategory.Id.Value }, attributes = new { make = "Ford", model = "Escape", year = 2022, mileage = 10 }
        });
        updated.StatusCode.ShouldBe(HttpStatusCode.OK);
        await InDb(async db =>
        {
            var ids = await db.LotCategories.Where(x => x.AuctionLotId == lot.Id).Select(x => x.VehicleCategoryId.Value).ToListAsync();
            ids.ShouldBe([newCategory.Id.Value]);
            return 0;
        });
        var rejected = await Client.PutAsJsonAsync("/lots", new
        {
            id = lot.Id.Value, title = "Must not save", description = "This update must roll back when category is missing.",
            categoryIds = new[] { Guid.NewGuid() }, attributes = new { }
        });
        rejected.StatusCode.ShouldBe(HttpStatusCode.NotFound);
        (await InDb(async db => await db.AuctionLots.SingleAsync(x => x.Id == lot.Id))).Title.ShouldBe("Updated lot");
    }

    [Fact]
    public async Task Update_unknown_lot_returns_not_found()
    {
        var category = await SeedCategory();
        var response = await Client.PutAsJsonAsync("/lots", new
        {
            id = Guid.NewGuid(), title = "Unknown lot", description = "Description for a lot that does not exist.",
            categoryIds = new[] { category.Id.Value }, attributes = new { }
        });
        response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Delete_lot_cascades_images_and_links_and_unknown_returns_not_found()
    {
        var category = await SeedCategory();
        var lot = CopartData.Lot();
        lot.SyncCategories([category.Id]);
        lot.AddImage("car.png");
        await InDb(async db => { db.AuctionLots.Add(lot); await db.SaveChangesAsync(); return 0; });
        (await Client.DeleteAsync($"/lots/{lot.Id.Value}")).StatusCode.ShouldBe(HttpStatusCode.NoContent);
        await InDb(async db =>
        {
            (await db.AuctionLots.AnyAsync(x => x.Id == lot.Id)).ShouldBeFalse();
            (await db.LotImages.AnyAsync(x => x.AuctionLotId == lot.Id)).ShouldBeFalse();
            (await db.LotCategories.AnyAsync(x => x.AuctionLotId == lot.Id)).ShouldBeFalse();
            return 0;
        });
        (await Client.DeleteAsync($"/lots/{lot.Id.Value}")).StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Upload_image_persists_record_and_unknown_lot_returns_not_found()
    {
        var category = await SeedCategory();
        var lot = CopartData.Lot();
        lot.SyncCategories([category.Id]);
        await InDb(async db => { db.AuctionLots.Add(lot); await db.SaveChangesAsync(); return 0; });
        using var content = new MultipartFormDataContent();
        content.Add(new ByteArrayContent([137, 80, 78, 71]), "File", "car.png");
        (await Client.PostAsync($"/lots/{lot.Id.Value}/images", content)).StatusCode.ShouldBe(HttpStatusCode.Created);
        (await InDb(db => db.LotImages.AnyAsync(x => x.AuctionLotId == lot.Id))).ShouldBeTrue();
        using var unknownContent = new MultipartFormDataContent();
        unknownContent.Add(new ByteArrayContent([137, 80, 78, 71]), "File", "car.png");
        (await Client.PostAsync($"/lots/{Guid.NewGuid()}/images", unknownContent)).StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }

    private async Task<Domain.VehicleCategories.VehicleCategory> SeedCategory(string? name = null)
    {
        var category = CopartData.Category(name);
        await InDb(async db => { db.VehicleCategories.Add(category); await db.SaveChangesAsync(); return 0; });
        return category;
    }

    private static object LotRequest(Guid categoryId, string? title = null) => new
    {
        title = title ?? $"2021 Toyota RAV4 {Guid.NewGuid():N}",
        description = "Repairable vehicle with front damage.", categoryIds = new[] { categoryId },
        attributes = new { make = "Toyota", model = "RAV4", year = 2021, mileage = 52000 }
    };

    private sealed record CategoryDto(Guid Id, string Name, DateTime CreatedAt);
    private sealed record LotDto(Guid Id);
    private sealed record LotListDto(Guid Id, CategoryDto[] Categories);
}
