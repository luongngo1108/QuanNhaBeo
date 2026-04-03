export interface OrderDetailItem {
    id?: string;
    dishId: string;
    dish?: {
        id: string;
        dishName: string;
        price: number;
        imageUrl: string;
        category: string;
    };
    quantity: number;
    unitPrice: number;
    subTotal: number;
    note?: string;
}

export interface OrderModel {
    id?: string;
    tableId: string;
    employeeId: string;
    status: string; // Pending / Paid / Cancelled
    totalAmount: number;
    note?: string;
    createdAt?: string;
    table?: {
        id: string;
        tableName: string;
        tableCode: string;
        branch?: { name: string };
    };
    employee?: {
        id: string;
        firstName: string;
        lastName: string;
    };
    orderDetails?: OrderDetailItem[];
}

export interface CreateOrderDTO {
    tableId: string;
    employeeId: string;
    note?: string;
    orderDetails: { dishId: string; quantity: number; note?: string; }[];
}
