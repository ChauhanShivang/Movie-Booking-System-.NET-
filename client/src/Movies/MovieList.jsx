import React, { useEffect, useState } from "react";

const MovieList = () => {
    const [movies, setMovies] = useState([]);

    useEffect(() => {
        fetch("http://localhost:5143/api/movies")
            .then((res) => res.json())
            .then((data) => {
                setMovies(data.movies);
            })
            .catch((err) => console.error("Error fetching movies:", err));
    }, []);

    const containerStyle = {
        padding: "2rem",
        maxWidth: "800px",
        margin: "2rem auto",
        backgroundColor: "#f9f9f9",
        borderRadius: "12px",
        boxShadow: "0 0 10px rgba(0, 0, 0, 0.1)",
        fontFamily: "Arial, sans-serif"
    };

    const titleStyle = {
        textAlign: "center",
        marginBottom: "1.5rem",
        fontSize: "1.8rem",
        color: "#333"
    };

    const tableStyle = {
        width: "100%",
        borderCollapse: "collapse",
        backgroundColor: "#fff"
    };

    const thStyle = {
        padding: "0.8rem 1rem",
        border: "1px solid #ddd",
        backgroundColor: "#333",
        color: "#fff",
        fontWeight: "600",
        textAlign: "center"
    };

    const tdStyle = {
        padding: "0.8rem 1rem",
        border: "1px solid #ddd",
        textAlign: "center"
    };

    return (
        <div style={containerStyle}>
            <h2 style={titleStyle}>Available Movies</h2>
            <table style={tableStyle}>
                <thead>
                    <tr>
                        <th style={thStyle}>Title</th>
                        <th style={thStyle}>Genre</th>
                        <th style={thStyle}>Duration</th>
                        <th style={thStyle}>Show Date</th>
                    </tr>
                </thead>
                <tbody>
                    {movies.map((movie, index) => (
                        <tr key={movie.id} style={{ backgroundColor: index % 2 === 0 ? "#f2f2f2" : "#fff" }}>
                            <td style={tdStyle}>{movie.title}</td>
                            <td style={tdStyle}>{movie.genre}</td>
                            <td style={tdStyle}>{movie.duration} min</td>
                            <td style={tdStyle}>
                                {movie.showTimes?.length > 0
                                    ? new Date(movie.showTimes[0].startTime).toLocaleDateString()
                                    : "No Shows"}
                            </td>
                        </tr>
                    ))}
                </tbody>
            </table>
        </div>
    );
};

export default MovieList;
