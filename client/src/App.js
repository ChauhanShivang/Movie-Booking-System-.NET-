// src/App.jsx
import { BrowserRouter as Router, Route, Routes } from 'react-router-dom';
import MovieList from './Movies/MovieList';
import Login from './Auth/Login'; // if you've added it
import Register from './Auth/Register'; // if you've added it
import BookingForm from './Bookings/BookingForm'; // if you've added it
import AllBookings from './Bookings/AllBookings'; // if you've added it

function App() {
    return (
        <Router>
            <Routes>
                <Route path="/" element={<MovieList />} />
                <Route path="/login" element={<Login />} />
                <Route path="/register" element={<Register />} />
                <Route path="/bookings" element={<BookingForm />} />
                <Route path="/allbookings" element={<AllBookings />} />
            </Routes>
        </Router>
    );
}

export default App;
