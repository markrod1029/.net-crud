import React from "react";
import { cn } from "../../lib/utils"; // or replace with simple string interpolation

type ButtonVariant =
    | "primary"
    | "secondary"
    | "outline"
    | "danger"
    | "ghost"
    | "link";

type ButtonSize = "sm" | "md" | "lg";

interface ButtonProps
    extends React.ButtonHTMLAttributes<HTMLButtonElement> {
    variant?: ButtonVariant;
    size?: ButtonSize;
}

const Button: React.FC<ButtonProps> = ({
    children,
    className,
    variant = "primary",
    size = "md",
    ...props
}) => {
    const baseStyles =
        "inline-flex items-center justify-center font-medium rounded-lg focus:outline-none transition-colors duration-200";

    const variants: Record<ButtonVariant, string> = {
        primary: "bg-blue-600 text-white hover:bg-blue-700",
        secondary: "bg-gray-200 text-gray-900 hover:bg-gray-300",
        outline: "border border-gray-300 text-gray-700 hover:bg-gray-100 hover:text-gray-900",
        danger: "bg-red-500 text-white hover:bg-red-600",
        ghost: "bg-transparent text-gray-700 hover:bg-gray-100",
        link: "text-blue-600 hover:underline bg-transparent",
    };

    const sizes: Record<ButtonSize, string> = {
        sm: "text-sm px-3 py-1.5",
        md: "text-base px-4 py-2",
        lg: "text-lg px-6 py-3",
    };

    return (
        <button
            className={cn(baseStyles, variants[variant], sizes[size], className)}
            {...props}
        >
            {children}
        </button>
    );
};

export default Button;
