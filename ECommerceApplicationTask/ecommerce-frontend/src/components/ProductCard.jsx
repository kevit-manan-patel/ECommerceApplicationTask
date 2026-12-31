
import { Link } from "react-router-dom";

function ProductCard({ product, onAddToCart, onBuyNow }) {

    const {
        productId,
        productName,
        productPrice,
        productDescription,
        stockQuantity,
        imageUrl,
        productRating
    } = product;

    const isOutOfStock = stockQuantity <= 0;

    return (

        <div className="group overflow-hidden rounded-2xl border border-gray-200 bg-white shadow-sm transition duration-300 hover:-translate-y-1 hover:shadow-xl">

            {/* Product Image */}
            <Link to={`/product/${productId}`}>

                <div className="relative flex h-64 items-center justify-center overflow-hidden bg-gray-50 p-5">

                    <img
                        src={imageUrl}
                        alt={productName}
                        className="h-full w-full object-contain transition duration-300 group-hover:scale-105"
                        loading="lazy"
                    />

                    {isOutOfStock && (

                        <span className="absolute right-3 top-3 rounded-full bg-red-100 px-3 py-1 text-xs font-semibold text-red-600">
                            Out of Stock
                        </span>

                    )}

                </div>

            </Link>


            {/* Product Information */}
            <div className="p-5">

                {/* Product ID and Rating */}
                <div className="mb-2 flex items-center justify-between gap-2">

                    <span className="text-xs font-semibold text-indigo-600">
                        Product #{productId}
                    </span>

                    {productRating != null && (

                        <span className="text-sm font-semibold text-amber-500">
                            ★ {productRating}/5
                        </span>

                    )}

                </div>


                {/* Product Name */}
                <Link to={`/product/${productId}`}>

                    <h3 className="mb-2 line-clamp-1 text-lg font-bold text-gray-900 transition hover:text-indigo-600">
                        {productName}
                    </h3>

                </Link>


                {/* Product Description */}
                <p className="mb-4 line-clamp-2 min-h-10 text-sm text-gray-500">
                    {productDescription}
                </p>


                {/* Price and Stock */}
                <div className="mb-4 flex items-center justify-between gap-2">

                    <span className="text-xl font-extrabold text-gray-900">
                        ₹{Number(productPrice).toLocaleString("en-IN")}
                    </span>

                    <span
                        className={`text-xs font-semibold ${isOutOfStock
                                ? "text-red-500"
                                : "text-green-600"
                            }`}
                    >
                        {isOutOfStock
                            ? "Unavailable"
                            : `${stockQuantity} in stock`}
                    </span>

                </div>


                {/* Action Buttons */}
                <div className="flex flex-col gap-2">

                    {/* Add to Cart */}
                    <button
                        onClick={() => onAddToCart(product)}
                        disabled={isOutOfStock}
                        className="w-full rounded-xl bg-indigo-600 py-3 text-sm font-semibold text-white transition hover:bg-indigo-700 active:scale-95 disabled:cursor-not-allowed disabled:bg-gray-300"
                    >
                        🛒 Add to Cart
                    </button>


                    {/* Buy Now */}
                    <button
                        onClick={() => onBuyNow(product)}
                        disabled={isOutOfStock}
                        className="w-full rounded-xl border border-indigo-600 py-3 text-sm font-semibold text-indigo-600 transition hover:bg-indigo-50 active:scale-95 disabled:cursor-not-allowed disabled:border-gray-300 disabled:text-gray-400"
                    >
                        Buy Now
                    </button>

                </div>

            </div>

        </div>

    );

}

export default ProductCard;
