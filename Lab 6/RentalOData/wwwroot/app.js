// Клієнт OData-сервісу: усі дані читаються та змінюються через /odata

const fullName = c => `${c.LastName} ${c.FirstName} ${c.MiddleName}`;
const money = v => v == null ? "—" : Number(v).toFixed(2);
const date = d => d ? d.split("-").reverse().join(".") : "";
const days = r => r.ReturnDate ? Math.max(1, (new Date(r.ReturnDate) - new Date(r.IssueDate)) / 86400000) : null;
const esc = s => String(s ?? "").replace(/[&<>"']/g, ch => ({ "&": "&amp;", "<": "&lt;", ">": "&gt;", '"': "&quot;", "'": "&#39;" })[ch]);
const quote = s => s.replace(/'/g, "''");

const entities = {
    clients: {
        set: "Clients", key: "ClientId", title: "Клієнти", one: "клієнта",
        query: "$expand=Rentals($select=RentalId)&$orderby=LastName,FirstName",
        search: s => `contains(LastName,'${s}') or contains(FirstName,'${s}') or contains(Phone,'${s}')`,
        columns: [
            ["ПІБ", c => fullName(c)],
            ["Паспорт", c => `${c.PassportSeries} ${c.PassportNumber}`],
            ["Адреса", c => `м. ${c.City}, ${c.StreetAddress}`],
            ["Телефон", c => c.Phone],
            ["Прокатів", c => c.Rentals.length, "num"]
        ],
        fields: [
            { name: "LastName", label: "Прізвище" },
            { name: "FirstName", label: "Ім'я" },
            { name: "MiddleName", label: "По батькові" },
            { name: "Phone", label: "Телефон", placeholder: "+380671234567" },
            { name: "PassportSeries", label: "Серія паспорта", placeholder: "КВ" },
            { name: "PassportNumber", label: "Номер паспорта", placeholder: "123456" },
            { name: "City", label: "Місто" },
            { name: "StreetAddress", label: "Вулиця, будинок, квартира" }
        ],
        detailsQuery: "$expand=Rentals($expand=Product;$orderby=IssueDate)",
        details: c => `
            <dl>
                <dt>Паспорт</dt><dd>${esc(c.PassportSeries)} ${esc(c.PassportNumber)}</dd>
                <dt>Адреса</dt><dd>м. ${esc(c.City)}, ${esc(c.StreetAddress)}</dd>
                <dt>Телефон</dt><dd>${esc(c.Phone)}</dd>
            </dl>
            <h3>Історія прокатів</h3>
            ${rentalsTable(c.Rentals.map(r => ({ ...r, Client: c })))}`,
        name: c => fullName(c)
    },
    products: {
        set: "Products", key: "ProductId", title: "Товари", one: "товар",
        query: "$expand=Rentals($select=RentalId)&$orderby=Name",
        search: s => `contains(Name,'${s}') or contains(Description,'${s}')`,
        columns: [
            ["Назва", p => p.Name],
            ["Опис", p => p.Description],
            ["Вартість, грн", p => money(p.Price), "num"],
            ["За добу, грн", p => money(p.DailyRate), "num"],
            ["Прокатів", p => p.Rentals.length, "num"]
        ],
        fields: [
            { name: "Name", label: "Назва", wide: true },
            { name: "Price", label: "Вартість товару, грн", type: "number" },
            { name: "DailyRate", label: "Вартість прокату за добу, грн", type: "number" },
            { name: "Description", label: "Опис", type: "textarea", wide: true }
        ],
        detailsQuery: "$expand=Rentals($expand=Client;$orderby=IssueDate)",
        details: p => `
            <dl>
                <dt>Опис</dt><dd>${esc(p.Description)}</dd>
                <dt>Вартість товару, грн</dt><dd>${money(p.Price)}</dd>
                <dt>Вартість прокату за добу, грн</dt><dd>${money(p.DailyRate)}</dd>
            </dl>
            <h3>Хто орендував цей товар</h3>
            ${rentalsTable(p.Rentals.map(r => ({ ...r, Product: p })))}`,
        name: p => p.Name
    },
    rentals: {
        set: "Rentals", key: "RentalId", title: "Записи прокату", one: "запис прокату",
        query: "$expand=Client,Product&$orderby=IssueDate,RentalId",
        search: s => `contains(Client/LastName,'${s}') or contains(Product/Name,'${s}')`,
        columns: [
            ["№", r => r.RentalId],
            ["Клієнт", r => fullName(r.Client)],
            ["Товар", r => r.Product.Name],
            ["Дата видачі", r => date(r.IssueDate)],
            ["Дата повернення", r => r.ReturnDate ? date(r.ReturnDate) : null],
            ["За добу, грн", r => money(r.Product.DailyRate), "num"],
            ["Діб", r => days(r) ?? "—", "num"],
            ["Сума, грн", r => money(days(r) == null ? null : days(r) * r.Product.DailyRate), "num"]
        ],
        fields: [
            { name: "ClientId", label: "Клієнт", type: "select", source: "Clients?$orderby=LastName,FirstName", text: fullName },
            { name: "ProductId", label: "Товар", type: "select", source: "Products?$orderby=Name", text: p => `${p.Name} (${money(p.DailyRate)} грн/доба)` },
            { name: "IssueDate", label: "Дата видачі", type: "date" },
            { name: "ReturnDate", label: "Дата повернення (порожньо — ще не повернено)", type: "date", optional: true }
        ],
        detailsQuery: "$expand=Client,Product",
        details: r => `
            <dl>
                <dt>Клієнт</dt><dd>${esc(fullName(r.Client))}, ${esc(r.Client.Phone)}</dd>
                <dt>Товар</dt><dd>${esc(r.Product.Name)}</dd>
                <dt>Дата видачі</dt><dd>${date(r.IssueDate)}</dd>
                <dt>Дата повернення</dt><dd>${r.ReturnDate ? date(r.ReturnDate) : "не повернено"}</dd>
                <dt>Вартість за добу, грн</dt><dd>${money(r.Product.DailyRate)}</dd>
                <dt>Діб</dt><dd>${days(r) ?? "—"}</dd>
                <dt>Сума, грн</dt><dd>${money(days(r) == null ? null : days(r) * r.Product.DailyRate)}</dd>
            </dl>`,
        name: r => `Прокат №${r.RentalId}`
    }
};

let current = "clients";
let editingId = null;

const $ = id => document.getElementById(id);

async function odata(path, options = {}) {
    const method = options.method ?? "GET";
    $("last-request").textContent = `${method} /odata/${decodeURIComponent(path)}`;

    const response = await fetch(`odata/${path}`, {
        ...options,
        headers: options.body ? { "Content-Type": "application/json" } : {}
    });

    if (!response.ok) {
        throw await readError(response);
    }

    return response.status === 204 ? null : response.json();
}

async function readError(response) {
    const text = await response.text();
    try {
        const data = JSON.parse(text);
        if (typeof data === "string") return [data];
        if (data.error) return data.error.details?.length ? data.error.details.map(d => d.message) : [data.error.message];
        return Object.values(data.errors ?? data).flat().filter(m => typeof m === "string");
    } catch {
        return [text || `Помилка ${response.status}`];
    }
}

function rentalsTable(rentals) {
    if (rentals.length === 0) return `<p class="muted">Записів прокату немає.</p>`;

    const rows = rentals.map(r => `
        <tr>
            <td>${r.RentalId}</td>
            <td>${esc(fullName(r.Client))}</td>
            <td>${esc(r.Product.Name)}</td>
            <td>${date(r.IssueDate)}</td>
            <td>${r.ReturnDate ? date(r.ReturnDate) : '<span class="badge">не повернено</span>'}</td>
            <td class="num">${money(days(r) == null ? null : days(r) * r.Product.DailyRate)}</td>
        </tr>`).join("");

    return `<table><thead><tr><th>№</th><th>Клієнт</th><th>Товар</th><th>Видача</th><th>Повернення</th>
        <th class="num">Сума, грн</th></tr></thead><tbody>${rows}</tbody></table>`;
}

async function loadList() {
    const entity = entities[current];
    const text = $("search").value.trim();
    let query = entity.query + "&$count=true";
    if (text) {
        query += "&$filter=" + encodeURIComponent(entity.search(quote(text)));
    }

    $("title").textContent = entity.title;
    $("head").innerHTML = "<tr>" + entity.columns.map(c => `<th class="${c[2] ?? ""}">${c[0]}</th>`).join("") + "<th></th></tr>";

    try {
        const data = await odata(`${entity.set}?${query}`);
        $("rows").innerHTML = data.value.map(item => `
            <tr>
                ${entity.columns.map(c => {
                    const value = c[1](item);
                    return `<td class="${c[2] ?? ""}">${value == null ? '<span class="badge">не повернено</span>' : esc(value)}</td>`;
                }).join("")}
                <td class="actions">
                    <button class="small" onclick="showDetails(${item[entity.key]})">Деталі</button>
                    <button class="small" onclick="openForm(${item[entity.key]})">Змінити</button>
                    <button class="small danger" onclick="remove(${item[entity.key]})">Видалити</button>
                </td>
            </tr>`).join("");
        $("count").textContent = `Усього записів: ${data["@odata.count"]}`;
    } catch (errors) {
        $("rows").innerHTML = "";
        $("count").textContent = errors.join(" ");
    }
}

async function showDetails(id) {
    const entity = entities[current];
    const item = await odata(`${entity.set}(${id})?${entity.detailsQuery}`);
    $("details-title").textContent = entity.name(item);
    $("details-body").innerHTML = entity.details(item);
    $("details-dialog").showModal();
}

async function openForm(id) {
    const entity = entities[current];
    editingId = id;
    const item = id ? await odata(`${entity.set}(${id})`) : {};

    $("form-title").textContent = id ? `Редагування: ${entity.name(item)}` : `Додати ${entity.one}`;
    $("form-errors").innerHTML = "";

    const html = [];
    for (const field of entity.fields) {
        const value = item[field.name] ?? "";
        let input;
        if (field.type === "select") {
            const options = (await odata(field.source)).value;
            const key = field.name;
            input = `<select name="${key}" required><option value="">— оберіть —</option>` +
                options.map(o => `<option value="${o[key]}" ${o[key] === value ? "selected" : ""}>${esc(field.text(o))}</option>`).join("") +
                "</select>";
        } else if (field.type === "textarea") {
            input = `<textarea name="${field.name}" rows="3" required>${esc(value)}</textarea>`;
        } else {
            const step = field.type === "number" ? 'step="0.01"' : "";
            const required = field.optional ? "" : "required";
            input = `<input name="${field.name}" type="${field.type ?? "text"}" ${step} value="${esc(value)}" placeholder="${field.placeholder ?? ""}" ${required} />`;
        }
        html.push(`<div class="${field.wide ? "wide" : ""}"><label>${field.label}</label>${input}</div>`);
    }

    $("fields").innerHTML = html.join("");
    $("form-dialog").showModal();
}

async function save(event) {
    event.preventDefault();
    const entity = entities[current];
    const form = new FormData($("form"));
    const body = {};

    for (const field of entity.fields) {
        const value = form.get(field.name).trim();
        if (field.type === "number" || field.type === "select") {
            body[field.name] = value === "" ? 0 : Number(value);
        } else if (field.optional && value === "") {
            body[field.name] = null;
        } else {
            body[field.name] = value;
        }
    }

    try {
        const path = editingId ? `${entity.set}(${editingId})` : entity.set;
        await odata(path, { method: editingId ? "PUT" : "POST", body: JSON.stringify(body) });
        $("form-dialog").close();
        await loadList();
    } catch (errors) {
        $("form-errors").innerHTML = errors.map(e => `<div>${esc(e)}</div>`).join("");
    }
}

async function remove(id) {
    const entity = entities[current];
    if (!confirm(`Видалити ${entity.one} №${id}?`)) return;

    try {
        await odata(`${entity.set}(${id})`, { method: "DELETE" });
        await loadList();
    } catch (errors) {
        alert(errors.join("\n"));
    }
}

document.querySelectorAll("nav button").forEach(button => button.addEventListener("click", () => {
    document.querySelector("nav button.active").classList.remove("active");
    button.classList.add("active");
    current = button.dataset.tab;
    $("search").value = "";
    loadList();
}));

$("search").addEventListener("input", loadList);
$("add").addEventListener("click", () => openForm(null));
$("form").addEventListener("submit", save);
$("cancel").addEventListener("click", () => $("form-dialog").close());
$("close-details").addEventListener("click", () => $("details-dialog").close());

loadList();
