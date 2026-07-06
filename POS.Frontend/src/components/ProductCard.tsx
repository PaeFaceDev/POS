import { Product } from '@/lib/api';
import { ShoppingCart } from 'lucide-react';
import { cn } from '@/lib/utils';

interface ProductCardProps {
  product: Product;
  onAddToCart: (product: Product) => void;
  className?: string;
}

export function ProductCard({ product, onAddToCart, className }: ProductCardProps) {
  return (
    <div
      className={cn(
        "bg-white dark:bg-gray-800 rounded-lg shadow-md p-4 hover:shadow-lg transition-shadow",
        className
      )}
    >
      <div className="aspect-square bg-gray-100 dark:bg-gray-700 rounded-md mb-3 flex items-center justify-center">
        <span className="text-gray-400 dark:text-gray-500 text-4xl">📦</span>
      </div>
      <h3 className="font-semibold text-lg mb-1 line-clamp-1">{product.name}</h3>
      <p className="text-sm text-gray-500 dark:text-gray-400 mb-2">{product.sku}</p>
      <p className="text-sm text-gray-600 dark:text-gray-300 mb-3 line-clamp-2">
        {product.description}
      </p>
      <div className="flex items-center justify-between">
        <div>
          <p className="text-xl font-bold text-green-600 dark:text-green-400">
            {product.price.amount.toFixed(2)} {product.price.currency}
          </p>
          <p className="text-xs text-gray-500 dark:text-gray-400">
            Stock: {product.stock}
          </p>
        </div>
        <button
          onClick={() => onAddToCart(product)}
          disabled={product.stock === 0}
          className={cn(
            "p-2 rounded-full transition-colors",
            product.stock === 0
              ? "bg-gray-300 cursor-not-allowed"
              : "bg-blue-500 hover:bg-blue-600 text-white"
          )}
        >
          <ShoppingCart className="w-5 h-5" />
        </button>
      </div>
    </div>
  );
}
