const $ = (selector) => document.querySelector(selector);
const lotsElement = $('#lots');
const message = $('#message');
const categories = new Map();

function notice(text, success = false) {
  message.textContent = text;
  message.className = success ? 'message success' : 'message';
}

function addCategory(category) {
  if (!category?.id || categories.has(category.id)) return;
  categories.set(category.id, category.name);
  const option = new Option(category.name, category.id);
  $('#category-id').add(option);
}

function populateLot(lot) {
  const fragment = $('#lot-template').content.cloneNode(true);
  const card = fragment.querySelector('.lot-card');
  card.querySelector('.year').textContent = lot.attributes?.year || 'Рік не вказано';
  card.querySelector('h3').textContent = lot.title;
  card.querySelector('.description').textContent = lot.description;
  card.querySelector('.make').textContent = lot.attributes?.make || '—';
  card.querySelector('.model').textContent = lot.attributes?.model || '—';
  card.querySelector('.mileage').textContent = lot.attributes?.mileage ? `${Number(lot.attributes.mileage).toLocaleString('uk-UA')} км` : '—';
  card.querySelector('.category').textContent = lot.categories?.map((category) => category.name).join(', ') || '—';
  card.querySelector('.delete').addEventListener('click', async () => {
    if (!confirm(`Видалити лот «${lot.title}»?`)) return;
    const response = await fetch(`/lots/${lot.id}`, { method: 'DELETE' });
    if (!response.ok) return notice('Не вдалося видалити лот.');
    notice('Лот видалено.', true);
    await loadLots();
  });
  return fragment;
}

async function loadLots() {
  notice('');
  lotsElement.innerHTML = '<p class="empty">Завантаження лотів…</p>';
  try {
    const response = await fetch('/lots');
    if (!response.ok) throw new Error();
    const lots = await response.json();
    lotsElement.innerHTML = '';
    lots.forEach((lot) => lot.categories?.forEach(addCategory));
    $('#lot-count').textContent = lots.length;
    $('#category-count').textContent = categories.size;
    if (!lots.length) {
      lotsElement.innerHTML = '<p class="empty">Лотів ще немає. Створи перший через форму ліворуч.</p>';
      return;
    }
    lots.forEach((lot) => lotsElement.append(populateLot(lot)));
  } catch {
    lotsElement.innerHTML = '<p class="empty">Не вдалося завантажити лоти. Перевір, чи API запущений.</p>';
  }
}

$('#category-form').addEventListener('submit', async (event) => {
  event.preventDefault();
  const response = await fetch('/vehicle-categories', { method: 'POST', headers: { 'Content-Type': 'application/json' }, body: JSON.stringify({ name: $('#category-name').value.trim() }) });
  if (!response.ok) return notice((await response.text()) || 'Не вдалося створити категорію.');
  const category = await response.json();
  addCategory(category);
  $('#category-id').value = category.id;
  $('#category-name').value = '';
  $('#category-count').textContent = categories.size;
  notice(`Категорію «${category.name}» створено. Тепер додай лот.`, true);
});

$('#lot-form').addEventListener('submit', async (event) => {
  event.preventDefault();
  const optionalNumber = (id) => $(id).value ? Number($(id).value) : null;
  const payload = { title: $('#title').value.trim(), description: $('#description').value.trim(), categoryIds: [$('#category-id').value], attributes: { make: $('#make').value.trim() || null, model: $('#model').value.trim() || null, year: optionalNumber('#year'), mileage: optionalNumber('#mileage') } };
  const response = await fetch('/lots', { method: 'POST', headers: { 'Content-Type': 'application/json' }, body: JSON.stringify(payload) });
  if (!response.ok) return notice((await response.text()) || 'Не вдалося створити лот.');
  $('#lot-form').reset();
  notice('Новий лот успішно створено.', true);
  await loadLots();
});

$('#refresh').addEventListener('click', loadLots);
loadLots();
