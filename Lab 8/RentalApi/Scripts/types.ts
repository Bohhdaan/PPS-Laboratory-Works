// Типи даних, які повертає та приймає Web API

export interface Client {
    clientId: number;
    lastName: string;
    firstName: string;
    middleName: string;
    passportSeries: string;
    passportNumber: string;
    city: string;
    streetAddress: string;
    phone: string;
}

export interface Product {
    productId: number;
    name: string;
    description: string;
    price: number;
    dailyRate: number;
}

export interface Rental {
    rentalId: number;
    clientId: number;
    clientName: string;
    productId: number;
    productName: string;
    issueDate: string;
    returnDate: string | null;
    dailyRate: number;
    days: number | null;
    cost: number | null;
}

export interface RentalInput {
    clientId: number;
    productId: number;
    issueDate: string;
    returnDate: string | null;
}

export interface RegularClient {
    clientId: number;
    fullName: string;
    phone: string;
    rentalsCount: number;
}

export interface Stats {
    clients: number;
    products: number;
    rentals: number;
    activeRentals: number;
    income: number;
    regularClients: RegularClient[];
}

export interface RentalFilter {
    search?: string;
    active?: boolean;
}
