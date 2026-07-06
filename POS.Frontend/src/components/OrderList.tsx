import { Order } from '@/lib/api';
import { cn } from '@/lib/utils';

interface OrderListProps {
  orders: Order[];
  className?: string;
}

export function OrderList({ orders, className }: OrderListProps) {
  const getStatusColor = (status: string) => {
    switch (status.toLowerCase()) {
      case 'pending':
        return 'bg-yellow-100 text-yellow-800 dark:bg-yellow-900 dark:text-yellow-200';
      case 'processing':
        return 'bg-blue-100 text-blue-800 dark:bg-blue-900 dark:text-blue-200';
      case 'completed':
        return 'bg-green-100 text-green-800 dark:bg-green-900 dark:text-green-200';
      case 'cancelled':
        return 'bg-red-100 text-red-800 dark:bg-red-900 dark:text-red-200';
      default:
        return 'bg-gray-100 text-gray-800 dark:bg-gray-700 dark:text-gray-200';
    }
  };

  return (
    <div className={cn("space-y-3", className)}>
      {orders.map((order) => (
        <div
          key={order.id}
          className="bg-white dark:bg-gray-800 rounded-lg shadow p-4 hover:shadow-md transition-shadow"
        >
          <div className="flex items-center justify-between mb-3">
            <div>
              <h3 className="font-semibold">{order.orderNumber}</h3>
              <p className="text-sm text-gray-500 dark:text-gray-400">
                {order.customerName}
              </p>
            </div>
            <span
              className={cn(
                "px-3 py-1 rounded-full text-xs font-medium",
                getStatusColor(order.status)
              )}
            >
              {order.status}
            </span>
          </div>
          <div className="space-y-1 mb-3">
            {order.orderItems.map((item, index) => (
              <div key={index} className="flex justify-between text-sm">
                <span className="text-gray-600 dark:text-gray-400">
                  {item.productName} x{item.quantity}
                </span>
                <span className="font-medium">{item.totalPrice.toFixed(2)}</span>
              </div>
            ))}
          </div>
          <div className="flex justify-between items-center pt-3 border-t dark:border-gray-700">
            <span className="text-sm text-gray-500 dark:text-gray-400">
              {new Date(order.orderDate).toLocaleString()}
            </span>
            <span className="text-lg font-bold text-green-600 dark:text-green-400">
              {order.totalAmount.toFixed(2)}
            </span>
          </div>
        </div>
      ))}
    </div>
  );
}
