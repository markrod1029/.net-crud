import React from "react";
import Button from "../components/atoms/button";

interface HeaderProps {
  activeTab: string;
  setActiveTab: (tab: string) => void;
}

const Header: React.FC<HeaderProps> = ({ activeTab, setActiveTab }) => {
  return (
    <header className="bg-white shadow-sm border-b">
      <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 flex justify-between items-center py-4">
        <h1 className="text-2xl font-bold text-gray-900">Product Dashboard</h1>

        <div className="flex gap-2">
          <Button
            variant={activeTab === "dashboard" ? "primary" : "outline"}
            onClick={() => setActiveTab("dashboard")}
          >
            Dashboard
          </Button>
          <Button
            variant={activeTab === "products" ? "primary" : "outline"}
            onClick={() => setActiveTab("products")}
          >
            Products
          </Button>
        </div>
      </div>
    </header>
  );
};

export default Header;
