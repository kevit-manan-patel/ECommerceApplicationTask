
import { Link } from "react-router-dom";

function Navbar({ searchTerm, setSearchTerm }) {
    return (
        <nav className="sticky top-0 z-50 border-b border-gray-200 bg-white">
            <div className="mx-auto flex max-w-7xl items-center justify-between gap-5 px-5 py-4">

                {/* Logo */}
                <Link to="/" className="text-2xl font-extrabold tracking-tight text-gray-900">
                    Shop<span className="text-indigo-600">Ease.</span>
                </Link>

                {/* Navigation */}
                <div className="hidden items-center gap-7 md:flex">
                    <Link to="/" className="font-medium text-gray-600 hover:text-indigo-600">
                        Home
                    </Link>

                    <Link to="/product" className="font-medium text-indigo-600">
                        Products
                    </Link>
                </div>

                {/* Search */}
                <div className="flex max-w-md flex-1 items-center rounded-xl border border-gray-200 bg-gray-50 px-3 py-2">
                    <span className="mr-2 text-gray-400">⌕</span>

                    <input
                        type="text"
                        placeholder="Search products..."
                        value={searchTerm}
                        onChange={(e) => setSearchTerm(e.target.value)}
                        className="w-full bg-transparent text-sm outline-none"
                    />

                    {searchTerm && (
                        <button
                            onClick={() => setSearchTerm("")}
                            className="text-gray-400 hover:text-gray-800"
                        >
                            ✕
                        </button>
                    )}
                </div>

                {/* Cart */}
                <Link
                    to="/cart"
                    className="relative rounded-xl bg-gray-100 px-4 py-2 text-sm font-semibold text-gray-800 hover:bg-gray-200"
                >
                    🛒 <span className="hidden sm:inline">Cart</span>
                </Link>

            </div>
        </nav>
    );
}

export default Navbar;
