// import { Link } from "react-router-dom";

// function Navbar() {
//   return (
//     <div style={{ padding: 10, background: "#ddd" }}>
//     {/* <Link to="/">Dashboard</Link> |  */}
// <Link to="/students">Students</Link> 
// {/* <Link to="/incidents">Incidents</Link> |  */}

//       <button
//         onClick={() => {
//           localStorage.removeItem("token");
//           window.location.href = "/login";
//         }}
//       >
//         Logout
//       </button>
//     </div>
//   );
// }


// export default Navbar;





import { Link, useNavigate } from "react-router-dom";
import "./Navbar.css";

function Navbar() {
  const navigate = useNavigate();

  const handleLogout = () => {
    localStorage.removeItem("token");
    navigate("/login");
  };

  return (
    <nav className="navbar">
      <div className="navbar-logo">
        School System
      </div>

      <div className="navbar-links">
        <Link to="/students" className="nav-link">
          Students
        </Link>

        <button onClick={handleLogout} className="logout-btn">
          Logout
        </button>
      </div>
    </nav>
  );
}

export default Navbar;