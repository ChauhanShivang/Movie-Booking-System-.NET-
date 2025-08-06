import { useState } from "react";
import axios from "axios";

export default function BookingForm() {
    const [bookingData, setBookingData] = useState({
        userId: "", // optional
        movieId: "",
        showTimeId: "",
        numberOfSeats: 1,
        totalPrice: 0,
        bookingDate: new Date().toISOString(), // ISO format
    });

    const handleChange = (e) => {
        const { name, value } = e.target;
        setBookingData((prev) => ({
            ...prev,
            [name]: name === "numberOfSeats" || name === "totalPrice" ? parseFloat(value) : value,
        }));
    };

    const handleSubmit = async (e) => {
        e.preventDefault();
        try {
            const res = await axios.post("http://localhost:5143/api/bookings", bookingData);
            console.log("Booking successful:", res.data);
        } catch (error) {
            console.error("Booking failed:", error);
        }
    };

    return (
        <form onSubmit={handleSubmit}>
            <input type="text" name="userId" placeholder="User ID (optional)" onChange={handleChange} />
            <input type="text" name="movieId" placeholder="Movie ID" required onChange={handleChange} />
            <input type="text" name="showTimeId" placeholder="ShowTime ID" required onChange={handleChange} />
            <input type="number" name="numberOfSeats" placeholder="Seats" required onChange={handleChange} />
            <input type="number" step="0.01" name="totalPrice" placeholder="Total Price" required onChange={handleChange} />
            <input type="datetime-local" name="bookingDate" onChange={handleChange} />

            <button type="submit">Book Now</button>
        </form>
    );
}
