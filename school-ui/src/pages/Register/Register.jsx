// import { useState } from "react";
// import api from "../../services/api";
// import { useNavigate } from "react-router-dom";

// function Register() {
//   const navigate = useNavigate();

//   const [name, setName] = useState("");
//   const [email, setEmail] = useState("");
//   const [password, setPassword] = useState("");

//   const handleRegister = async () => {
//     try {
//       await api.post("/Auth/register-teacher", {
//         name,
//         email,
//         password
//       });

//       alert("Teacher registered successfully");
//       navigate("/login");

//     } catch (err) {
//       console.log(err.response?.data || err.message);
//     }
//   };

//   return (
//     <div>
//       <h2>Teacher Register</h2>

//       <input placeholder="Name" onChange={(e) => setName(e.target.value)} />
//       <input placeholder="Email" onChange={(e) => setEmail(e.target.value)} />
//       <input type="password" placeholder="Password" onChange={(e) => setPassword(e.target.value)} />

//       <button onClick={handleRegister}>
//         Register
//       </button>
//     </div>
//   );
// }

// export default Register;