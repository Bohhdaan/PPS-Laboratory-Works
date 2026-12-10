import type { Client, Product, Rental, RentalFilter, RentalInput, Stats } from "./types.js";

// Помилка API з переліком повідомлень і назвами полів, у яких знайдено помилки
export class ApiError extends Error {
    constructor(public status: number, public messages: string[], public fields: string[]) {
        super(messages.join("\n"));
    }
}

interface ProblemDetails {
    title?: string;
    errors?: Record<string, string[]>;
}

async function request<T>(method: string, url: string, body?: unknown): Promise<T> {
    let response: Response;
    try {
        response = await fetch(url, {
            method,
            headers: body === undefined ? {} : { "Content-Type": "application/json" },
            body: body === undefined ? undefined : JSON.stringify(body)
        });
    } catch {
        throw new ApiError(0, ["Сервер недоступний. Перевірте, чи запущено застосунок."], []);
    }

    if (!response.ok) {
        throw await toError(response);
    }

    return response.status === 204 ? (undefined as T) : (await response.json()) as T;
}

async function toError(response: Response): Promise<ApiError> {
    const fallback = response.status === 404 ? "Запис не знайдено." : `Помилка сервера (${response.status}).`;
    try {
        const problem = (await response.json()) as ProblemDetails;
        if (problem.errors) {
            const fields = Object.keys(problem.errors).map(key => key.replace("$.", "").toLowerCase());
            // Службові англійські повідомлення ASP.NET замінюються зрозумілими українськими
            const messages = Object.values(problem.errors).flat()
                .filter(m => !/^The \w+ field is required\.$/.test(m))
                .map(m => m.startsWith("The JSON value") ? "Некоректне значення одного з полів" : m);
            return new ApiError(response.status, [...new Set(messages)], fields);
        }
        return new ApiError(response.status, [problem.title && response.status !== 404 ? problem.title : fallback], []);
    } catch {
        return new ApiError(response.status, [fallback], []);
    }
}

function query(params: Record<string, string | number | boolean | undefined>): string {
    const search = new URLSearchParams();
    for (const [key, value] of Object.entries(params)) {
        if (value !== undefined && value !== "") {
            search.set(key, String(value));
        }
    }
    const text = search.toString();
    return text ? `?${text}` : "";
}

export const api = {
    stats: () => request<Stats>("GET", "/api/stats"),

    clients: {
        list: (search = "") => request<Client[]>("GET", `/api/clients${query({ search })}`),
        get: (id: number) => request<Client>("GET", `/api/clients/${id}`),
        rentals: (id: number) => request<Rental[]>("GET", `/api/clients/${id}/rentals`),
        create: (client: Omit<Client, "clientId">) => request<Client>("POST", "/api/clients", client),
        update: (id: number, client: Omit<Client, "clientId">) => request<void>("PUT", `/api/clients/${id}`, client),
        remove: (id: number) => request<void>("DELETE", `/api/clients/${id}`)
    },

    products: {
        list: (search = "") => request<Product[]>("GET", `/api/products${query({ search })}`),
        get: (id: number) => request<Product>("GET", `/api/products/${id}`),
        rentals: (id: number) => request<Rental[]>("GET", `/api/products/${id}/rentals`),
        create: (product: Omit<Product, "productId">) => request<Product>("POST", "/api/products", product),
        update: (id: number, product: Omit<Product, "productId">) => request<void>("PUT", `/api/products/${id}`, product),
        remove: (id: number) => request<void>("DELETE", `/api/products/${id}`)
    },

    rentals: {
        list: (filter: RentalFilter) => request<Rental[]>("GET", `/api/rentals${query({ search: filter.search, active: filter.active })}`),
        get: (id: number) => request<Rental>("GET", `/api/rentals/${id}`),
        create: (rental: RentalInput) => request<Rental>("POST", "/api/rentals", rental),
        update: (id: number, rental: RentalInput) => request<void>("PUT", `/api/rentals/${id}`, rental),
        returnItem: (id: number) => request<Rental>("POST", `/api/rentals/${id}/return`),
        remove: (id: number) => request<void>("DELETE", `/api/rentals/${id}`)
    }
};
