import React, { useEffect, useState } from 'react';
import axios from 'axios';

const AllBookings = () => {
    const [bookings, setBookings] = useState([]);
    const [error, setError] = useState('');

    useEffect(() => {
        const fetchBookings = async () => {
            try {
                const response = await axios.get('http://localhost:5143/api/bookings');
                setBookings(response.data);
            } catch (err) {
                console.error('Failed to fetch bookings:', err);
                setError('Failed to fetch bookings.');
            }
        };

        fetchBookings();
    }, []);

    return (
        <div style={{ padding: '1rem' }}>
            <h2>All Bookings</h2>
            {error && <p style={{ color: 'red' }}>{error}</p>}
            {bookings.length === 0 ? (
                <p>No bookings available.</p>
            ) : (
                <table border="1" cellPadding="8" cellSpacing="0">
                    <thead>
                        <tr>
                            <th>Booking ID</th>
                            <th>User ID</th>
                            <th>Movie ID</th>
                            <th>Show Time ID</th>
                            <th>Seats</th>
                            <th>Total Price</th>
                            <th>Booking Date</th>
                        </tr>
                    </thead>
                    <tbody>
                        {bookings.map((booking) => (
                            <tr key={booking.id}>
                                <td>{booking.id}</td>
                                <td>{booking.userId || 'Guest'}</td>
                                <td>{booking.movieId}</td>
                                <td>{booking.showTimeId}</td>
                                <td>{booking.numberOfSeats}</td>
                                <td>₹{booking.totalPrice.toFixed(2)}</td>
                                <td>{new Date(booking.bookingDate).toLocaleString()}</td>
                            </tr>
                        ))}
                    </tbody>
                </table>
            )}
        </div>
    );
};

export default AllBookings;
