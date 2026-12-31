
import { useEffect, useMemo, useState } from "react";

import { getAllProducts } from "../services/productService";
import ProductCard from "../components/ProductCard";

function Products({ searchTerm }) {

    const [products, setProducts] = useState([]);

    const [loading, setLoading] = useState(true);

    const [error, setError] = useState("");

    const [sortOrder, setSortOrder] = useState("default");


    // Fetch products from backend
    const fetchProducts = async () => {

        try {

            setLoading(true);
            setError("");

            const data = await getAllProducts();

            console.log("Products received:", data);

            // Handle API response
            let productList = [];

            if (Array.isArray(data)) {
                productList = data;
            }
            else if (Array.isArray(data?.data)) {
                productList = data.data;
            }
            else if (Array.isArray(data?.products)) {
                productList = data.products;
            }
            else {
                throw new Error("Invalid product response from API.");
            }

            setProducts(productList);

        }
        catch (err) {

            console.error("Product fetching error:", err);

            setError(
                err.response?.data?.message ||
                err.message ||
                "Unable to load products. Please try again."
            );

        }
        finally {

            setLoading(false);

        }

    };


    // Fetch products when component loads
    useEffect(() => {

        fetchProducts();

    }, []);


    // Add product to cart
    const handleAddToCart = (product) => {

        console.log("Adding product to cart:", product);

        alert(`${product.productName} selected for adding to cart!`);

        // Cart API integration will be implemented next.

    };


    // Buy product directly
    const handleBuyNow = (product) => {

        console.log("Buying product:", product);

        alert(`You selected ${product.productName} to buy!`);

        // Checkout integration will be implemented next.

    };


    // Search and sort products
    const filteredProducts = useMemo(() => {

        const search = (searchTerm || "").trim().toLowerCase();

        let result = products.filter((product) => {

            const name = product.productName ?? "";

            const description = product.productDescription ?? "";

            return (
                name.toLowerCase().includes(search) ||
                description.toLowerCase().includes(search)
            );

        });


        // Price: Low to High
        if (sortOrder === "lowToHigh") {

            result.sort((a, b) =>
                Number(a.productPrice) - Number(b.productPrice)
            );

        }

        // Price: High to Low
        else if (sortOrder === "highToLow") {

            result.sort((a, b) =>
                Number(b.productPrice) - Number(a.productPrice)
            );

        }

        return result;

    }, [products, searchTerm, sortOrder]);


    // Loading UI
    if (loading) {

        return (

            <div className="flex min-h-[60vh] items-center justify-center">

                <div className="text-center">

                    <div className="mx-auto mb-4 h-12 w-12 animate-spin rounded-full border-4 border-indigo-200 border-t-indigo-600"></div>

                    <p className="font-medium text-gray-600">
                        Loading products...
                    </p>

                </div>

            </div>

        );

    }


    // Error UI
    if (error) {

        return (

            <div className="flex min-h-[60vh] flex-col items-center justify-center gap-4 px-5">

                <p className="text-lg font-semibold text-red-600">
                    {error}
                </p>

                <button
                    onClick={fetchProducts}
                    className="rounded-xl bg-indigo-600 px-5 py-3 font-semibold text-white hover:bg-indigo-700"
                >
                    Try Again
                </button>

            </div>

        );

    }


    // Main Products UI
    return (

        <main className="mx-auto min-h-screen max-w-7xl px-5 py-10">


            {/* Page Heading */}
            <section className="mb-10">

                <p className="mb-2 font-semibold uppercase tracking-widest text-indigo-600">
                    Welcome to ShopEase
                </p>

                <h1 className="text-3xl font-extrabold text-gray-900 md:text-4xl">
                    Discover Our Products
                </h1>

                <p className="mt-3 max-w-2xl text-gray-500">
                    Explore our collection and find the products
                    that suit your needs.
                </p>

            </section>


            {/* Products Heading and Sorting */}
            <section className="mb-6 flex flex-wrap items-center justify-between gap-4">

                <div>

                    <h2 className="text-xl font-bold text-gray-900">
                        All Products
                    </h2>

                    <p className="mt-1 text-sm text-gray-500">
                        {filteredProducts.length} products found
                    </p>

                </div>


                {/* Sorting */}
                <select
                    value={sortOrder}
                    onChange={(e) => setSortOrder(e.target.value)}
                    className="rounded-xl border border-gray-200 bg-white px-4 py-3 text-sm outline-none focus:border-indigo-500"
                >

                    <option value="default">
                        Sort by: Default
                    </option>

                    <option value="lowToHigh">
                        Price: Low to High
                    </option>

                    <option value="highToLow">
                        Price: High to Low
                    </option>

                </select>

            </section>


            {/* Product Cards */}
            {filteredProducts.length > 0 ? (

                <div className="grid grid-cols-1 gap-6 sm:grid-cols-2 lg:grid-cols-3 xl:grid-cols-4">

                    {filteredProducts.map((product) => (

                        <ProductCard

                            key={product.productId}

                            product={product}

                            onAddToCart={handleAddToCart}

                            onBuyNow={handleBuyNow}

                        />

                    ))}

                </div>

            ) : (

                // No Products Found
                <div className="rounded-2xl border border-dashed border-gray-300 py-20 text-center">

                    <p className="mb-3 text-4xl">
                        🔍
                    </p>

                    <h3 className="text-xl font-bold text-gray-800">
                        No products found
                    </h3>

                    <p className="mt-2 text-gray-500">
                        Try searching with another product name or description.
                    </p>

                </div>

            )}

        </main>

    );

}

export default Products;
