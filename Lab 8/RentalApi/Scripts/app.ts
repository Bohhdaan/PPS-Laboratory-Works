import { api, ApiError } from "./api.js";
import type { Client, Product, Rental, RentalInput } from "./types.js";

// ---------- Допоміжні функції ----------

const $ = <T extends HTMLElement>(id: string) => document.getElementById(id) as T;

const esc = (value: unknown): string =>
    String(value ?? "").replace(/[&<>"']/g, ch => ({ "&": "&amp;", "<": "&lt;", ">": "&gt;", '"': "&quot;", "'": "&#39;" })[ch]!);

const money = (value: number | null): string => value === null ? "—" : value.toFixed(2);
const date = (value: string | null): string => value ? value.split("-").reverse().join(".") : "";
const today = (): string => new Date().toISOString().slice(0, 10);
const fullName = (c: Client): string => `${c.lastName} ${c.firstName} ${c.middleName}`;

function toast(text: string, isError = false): void {
    const box = $("toast");
    box.textContent = text;
    box.className = isError ? "toast error show" : "toast show";
    window.setTimeout(() => box.classList.remove("show"), 3500);
}

function showError(error: unknown): void {
    toast(error instanceof ApiError ? error.messages.join(" ") : "Сталася непередбачена помилка.", true);
}

function statusBadge(rental: Rental): string {
    return rental.returnDate
        ? '<span class="badge done">повернено</span>'
        : '<span class="badge active">у прокаті</span>';
}

function rentalsTable(rentals: Rental[]): string {
    if (rentals.length === 0) {
        return '<p class="muted">Записів прокату немає.</p>';
    }

    const rows = rentals.map(r => `
        <tr>
            <td>${r.rentalId}</td>
            <td>${esc(r.clientName)}</td>
            <td>${esc(r.productName)}</td>
            <td>${date(r.issueDate)}</td>
            <td>${date(r.returnDate)}</td>
            <td>${statusBadge(r)}</td>
            <td class="num">${money(r.cost)}</td>
        </tr>`).join("");

    return `<table><thead><tr><th>№</th><th>Клієнт</th><th>Товар</th><th>Видача</th><th>Повернення</th>
        <th>Статус</th><th class="num">Сума, грн</th></tr></thead><tbody>${rows}</tbody></table>`;
}

// ---------- Форма в модальному вікні ----------

interface Field {
    name: string;
    label: string;
    type?: "text" | "number" | "date" | "textarea" | "select";
    placeholder?: string;
    optional?: boolean;
    wide?: boolean;
    options?: { value: number; text: string }[];
}

type FormValues = Record<string, string | number | null>;

let submitForm: ((values: FormValues) => Promise<void>) | null = null;
let formFields: Field[] = [];

function openForm(title: string, fields: Field[], values: object, onSubmit: (values: FormValues) => Promise<void>): void {
    formFields = fields;
    submitForm = onSubmit;
    $("form-title").textContent = title;
    $("form-errors").innerHTML = "";

    $("form-fields").innerHTML = fields.map(field => {
        const value = (values as Record<string, unknown>)[field.name] ?? "";
        const required = field.optional ? "" : "required";
        let input: string;

        if (field.type === "select") {
            input = `<select name="${field.name}" ${required}><option value="">— оберіть —</option>` +
                (field.options ?? []).map(o =>
                    `<option value="${o.value}" ${o.value === value ? "selected" : ""}>${esc(o.text)}</option>`).join("") +
                "</select>";
        } else if (field.type === "textarea") {
            input = `<textarea name="${field.name}" rows="3" ${required}>${esc(value)}</textarea>`;
        } else {
            const step = field.type === "number" ? 'step="0.01" min="0.01"' : "";
            input = `<input name="${field.name}" type="${field.type ?? "text"}" ${step} value="${esc(value)}"
                placeholder="${esc(field.placeholder ?? "")}" ${required} />`;
        }

        return `<label class="${field.wide ? "wide" : ""}"><span>${field.label}</span>${input}</label>`;
    }).join("");

    $<HTMLDialogElement>("form-dialog").showModal();
}

function readForm(): FormValues {
    const data = new FormData($<HTMLFormElement>("form"));
    const values: FormValues = {};

    for (const field of formFields) {
        const text = String(data.get(field.name) ?? "").trim();
        if (field.type === "number" || field.type === "select") {
            values[field.name] = text === "" ? 0 : Number(text);
        } else if (field.optional && text === "") {
            values[field.name] = null;
        } else {
            values[field.name] = text;
        }
    }

    return values;
}

async function onFormSubmit(event: SubmitEvent): Promise<void> {
    event.preventDefault();
    if (!submitForm) {
        return;
    }

    const form = $<HTMLFormElement>("form");
    form.querySelectorAll(".invalid").forEach(el => el.classList.remove("invalid"));
    const button = form.querySelector<HTMLButtonElement>("button[type=submit]")!;
    button.disabled = true;

    try {
        await submitForm(readForm());
        $<HTMLDialogElement>("form-dialog").close();
    } catch (error) {
        if (error instanceof ApiError) {
            $("form-errors").innerHTML = error.messages.map(m => `<div>${esc(m)}</div>`).join("");
            for (const field of error.fields) {
                form.querySelector(`[name="${CSS.escape(formFields.find(f => f.name.toLowerCase() === field)?.name ?? field)}"]`)
                    ?.classList.add("invalid");
            }
        } else {
            showError(error);
        }
    } finally {
        button.disabled = false;
    }
}

function showDetails(title: string, html: string): void {
    $("details-title").textContent = title;
    $("details-body").innerHTML = html;
    $<HTMLDialogElement>("details-dialog").showModal();
}

// ---------- Головна ----------

async function loadHome(): Promise<void> {
    const stats = await api.stats();
    $("stat-clients").textContent = String(stats.clients);
    $("stat-products").textContent = String(stats.products);
    $("stat-rentals").textContent = String(stats.rentals);
    $("stat-active").textContent = String(stats.activeRentals);
    $("stat-income").textContent = money(stats.income);

    $("regular-clients").innerHTML = stats.regularClients.map(c => `
        <tr>
            <td>${esc(c.fullName)}</td>
            <td>${esc(c.phone)}</td>
            <td class="num">${c.rentalsCount}</td>
        </tr>`).join("");
}

// ---------- Клієнти ----------

const clientFields: Field[] = [
    { name: "lastName", label: "Прізвище" },
    { name: "firstName", label: "Ім'я" },
    { name: "middleName", label: "По батькові" },
    { name: "phone", label: "Телефон", placeholder: "+380671234567" },
    { name: "passportSeries", label: "Серія паспорта", placeholder: "КВ" },
    { name: "passportNumber", label: "Номер паспорта", placeholder: "123456" },
    { name: "city", label: "Місто" },
    { name: "streetAddress", label: "Вулиця, будинок, квартира", placeholder: "вул. Хрещатик, 22, кв. 14" }
];

async function loadClients(): Promise<void> {
    const clients = await api.clients.list($<HTMLInputElement>("client-search").value);
    $("client-count").textContent = `Знайдено клієнтів: ${clients.length}`;
    $("client-rows").innerHTML = clients.map(c => `
        <tr>
            <td>${esc(fullName(c))}</td>
            <td>${esc(c.passportSeries)} ${esc(c.passportNumber)}</td>
            <td>м. ${esc(c.city)}, ${esc(c.streetAddress)}</td>
            <td>${esc(c.phone)}</td>
            <td class="actions">
                <button class="small" data-action="client-details" data-id="${c.clientId}">Деталі</button>
                <button class="small" data-action="client-edit" data-id="${c.clientId}">Змінити</button>
                <button class="small danger" data-action="client-delete" data-id="${c.clientId}">Видалити</button>
            </td>
        </tr>`).join("") || '<tr><td colspan="5" class="muted">Клієнтів не знайдено.</td></tr>';
}

async function clientDetails(id: number): Promise<void> {
    const [client, rentals] = await Promise.all([api.clients.get(id), api.clients.rentals(id)]);
    showDetails(fullName(client), `
        <dl>
            <dt>Паспорт</dt><dd>${esc(client.passportSeries)} ${esc(client.passportNumber)}</dd>
            <dt>Адреса</dt><dd>м. ${esc(client.city)}, ${esc(client.streetAddress)}</dd>
            <dt>Телефон</dt><dd>${esc(client.phone)}</dd>
        </dl>
        <h3>Історія прокатів</h3>
        ${rentalsTable(rentals)}`);
}

async function clientForm(id?: number): Promise<void> {
    const client = id ? await api.clients.get(id) : {};
    openForm(id ? "Редагування клієнта" : "Новий клієнт", clientFields, client, async values => {
        const data = values as unknown as Omit<Client, "clientId">;
        if (id) {
            await api.clients.update(id, data);
        } else {
            await api.clients.create(data);
        }
        toast("Дані клієнта збережено.");
        await refreshAll();
    });
}

async function clientDelete(id: number): Promise<void> {
    const client = await api.clients.get(id);
    if (!confirm(`Видалити клієнта «${fullName(client)}»?`)) {
        return;
    }
    await api.clients.remove(id);
    toast("Клієнта видалено.");
    await refreshAll();
}

// ---------- Товари ----------

const productFields: Field[] = [
    { name: "name", label: "Назва", wide: true },
    { name: "price", label: "Вартість товару, грн", type: "number" },
    { name: "dailyRate", label: "Вартість прокату за добу, грн", type: "number" },
    { name: "description", label: "Опис", type: "textarea", wide: true }
];

async function loadProducts(): Promise<void> {
    const products = await api.products.list($<HTMLInputElement>("product-search").value);
    $("product-count").textContent = `Знайдено товарів: ${products.length}`;
    $("product-rows").innerHTML = products.map(p => `
        <tr>
            <td>${esc(p.name)}</td>
            <td>${esc(p.description)}</td>
            <td class="num">${money(p.price)}</td>
            <td class="num">${money(p.dailyRate)}</td>
            <td class="actions">
                <button class="small" data-action="product-details" data-id="${p.productId}">Деталі</button>
                <button class="small" data-action="product-edit" data-id="${p.productId}">Змінити</button>
                <button class="small danger" data-action="product-delete" data-id="${p.productId}">Видалити</button>
            </td>
        </tr>`).join("") || '<tr><td colspan="5" class="muted">Товарів не знайдено.</td></tr>';
}

async function productDetails(id: number): Promise<void> {
    const [product, rentals] = await Promise.all([api.products.get(id), api.products.rentals(id)]);
    showDetails(product.name, `
        <dl>
            <dt>Опис</dt><dd>${esc(product.description)}</dd>
            <dt>Вартість товару, грн</dt><dd>${money(product.price)}</dd>
            <dt>Вартість прокату за добу, грн</dt><dd>${money(product.dailyRate)}</dd>
        </dl>
        <h3>Історія прокатів товару</h3>
        ${rentalsTable(rentals)}`);
}

async function productForm(id?: number): Promise<void> {
    const product = id ? await api.products.get(id) : {};
    openForm(id ? "Редагування товару" : "Новий товар", productFields, product, async values => {
        const data = values as unknown as Omit<Product, "productId">;
        if (id) {
            await api.products.update(id, data);
        } else {
            await api.products.create(data);
        }
        toast("Товар збережено.");
        await refreshAll();
    });
}

async function productDelete(id: number): Promise<void> {
    const product = await api.products.get(id);
    if (!confirm(`Видалити товар «${product.name}»?`)) {
        return;
    }
    await api.products.remove(id);
    toast("Товар видалено.");
    await refreshAll();
}

// ---------- Прокати ----------

async function loadRentals(): Promise<void> {
    const status = $<HTMLSelectElement>("rental-status").value;
    const rentals = await api.rentals.list({
        search: $<HTMLInputElement>("rental-search").value,
        active: status === "" ? undefined : status === "active"
    });

    $("rental-count").textContent = `Знайдено записів: ${rentals.length}`;
    $("rental-rows").innerHTML = rentals.map(r => `
        <tr>
            <td>${r.rentalId}</td>
            <td>${esc(r.clientName)}</td>
            <td>${esc(r.productName)}</td>
            <td>${date(r.issueDate)}</td>
            <td>${date(r.returnDate)}</td>
            <td>${statusBadge(r)}</td>
            <td class="num">${money(r.dailyRate)}</td>
            <td class="num">${r.days ?? "—"}</td>
            <td class="num">${money(r.cost)}</td>
            <td class="actions">
                ${r.returnDate ? "" : `<button class="small primary" data-action="rental-return" data-id="${r.rentalId}">Повернути</button>`}
                <button class="small" data-action="rental-edit" data-id="${r.rentalId}">Змінити</button>
                <button class="small danger" data-action="rental-delete" data-id="${r.rentalId}">Видалити</button>
            </td>
        </tr>`).join("") || '<tr><td colspan="10" class="muted">Записів прокату не знайдено.</td></tr>';
}

async function rentalForm(id?: number): Promise<void> {
    const [clients, products, rental] = await Promise.all([
        api.clients.list(),
        api.products.list(),
        id ? api.rentals.get(id) : Promise.resolve(null)
    ]);

    const fields: Field[] = [
        { name: "clientId", label: "Клієнт", type: "select", wide: true,
          options: clients.map(c => ({ value: c.clientId, text: fullName(c) })) },
        { name: "productId", label: "Товар", type: "select", wide: true,
          options: products.map(p => ({ value: p.productId, text: `${p.name} (${money(p.dailyRate)} грн/доба)` })) },
        { name: "issueDate", label: "Дата видачі", type: "date" },
        { name: "returnDate", label: "Дата повернення (порожньо — ще не повернено)", type: "date", optional: true }
    ];

    const values = rental ?? { issueDate: today() };
    openForm(id ? `Редагування прокату №${id}` : "Оформлення прокату", fields, values, async formValues => {
        const data = formValues as unknown as RentalInput;
        if (id) {
            await api.rentals.update(id, data);
        } else {
            await api.rentals.create(data);
        }
        toast("Прокат збережено.");
        await refreshAll();
    });
}

async function rentalReturn(id: number): Promise<void> {
    if (!confirm(`Оформити повернення товару за прокатом №${id} сьогоднішньою датою?`)) {
        return;
    }
    const rental = await api.rentals.returnItem(id);
    toast(`Товар повернено. Діб: ${rental.days}, до сплати: ${money(rental.cost)} грн.`);
    await refreshAll();
}

async function rentalDelete(id: number): Promise<void> {
    if (!confirm(`Видалити запис прокату №${id}?`)) {
        return;
    }
    await api.rentals.remove(id);
    toast("Запис прокату видалено.");
    await refreshAll();
}

// ---------- Навігація та події ----------

const loaders: Record<string, () => Promise<void>> = {
    home: loadHome,
    clients: loadClients,
    products: loadProducts,
    rentals: loadRentals
};

let currentSection = "home";

async function refreshAll(): Promise<void> {
    await loaders[currentSection]();
}

async function showSection(name: string): Promise<void> {
    currentSection = name;
    document.querySelectorAll<HTMLElement>("main > section").forEach(s => s.hidden = s.id !== name);
    document.querySelectorAll("nav button").forEach(b => b.classList.toggle("active", (b as HTMLElement).dataset.section === name));
    await loaders[name]();
}

const actions: Record<string, (id: number) => Promise<void>> = {
    "client-details": clientDetails,
    "client-edit": clientForm,
    "client-delete": clientDelete,
    "product-details": productDetails,
    "product-edit": productForm,
    "product-delete": productDelete,
    "rental-return": rentalReturn,
    "rental-edit": rentalForm,
    "rental-delete": rentalDelete
};

// Обгортка для обробників подій: помилки показуються повідомленням, а не губляться
function safe(action: () => Promise<void>): () => void {
    return () => { action().catch(showError); };
}

function debounce(action: () => Promise<void>): () => void {
    let timer = 0;
    return () => {
        window.clearTimeout(timer);
        timer = window.setTimeout(safe(action), 250);
    };
}

document.querySelectorAll<HTMLButtonElement>("nav button").forEach(button =>
    button.addEventListener("click", safe(() => showSection(button.dataset.section!))));

document.addEventListener("click", event => {
    const target = (event.target as HTMLElement).closest<HTMLElement>("[data-action]");
    if (target) {
        safe(() => actions[target.dataset.action!](Number(target.dataset.id)))();
    }
});

$("add-client").addEventListener("click", safe(() => clientForm()));
$("add-product").addEventListener("click", safe(() => productForm()));
$("add-rental").addEventListener("click", safe(() => rentalForm()));
$("home-add-rental").addEventListener("click", safe(() => rentalForm()));
$("client-search").addEventListener("input", debounce(loadClients));
$("product-search").addEventListener("input", debounce(loadProducts));
$("rental-search").addEventListener("input", debounce(loadRentals));
$("rental-status").addEventListener("change", safe(loadRentals));

$<HTMLFormElement>("form").addEventListener("submit", event => { onFormSubmit(event).catch(showError); });
$("form-cancel").addEventListener("click", () => $<HTMLDialogElement>("form-dialog").close());
$("details-close").addEventListener("click", () => $<HTMLDialogElement>("details-dialog").close());

safe(() => showSection("home"))();
