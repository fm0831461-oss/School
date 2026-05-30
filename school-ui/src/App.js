

// import { BrowserRouter, Routes, Route } from "react-router-dom";

// import Login from "./pages/login/Login";
// import Dashboard from "./pages/Dashboard/Dashboard";
// import Students from "./pages/Student/Student";
// import Incidents from "./pages/Incident/Incident";

// // import Landing from "./pages/Landing/Landing";
// // import Register from "./pages/Register/Register";

// import ProtectedRoute from "./components/ProtectedRoute";

// function App() {
//   return (
//     <BrowserRouter>
//       <Routes>

//         {/* ⭐ Landing (أول صفحة) */}
//         <Route path="/" element={<Landing />} />

//         {/* Auth */}
//         <Route path="/login" element={<Login />} />
//         <Route path="/register" element={<Register />} />

//         {/* Protected */}
//         <Route element={<ProtectedRoute />}>

//           <Route path="/dashboard/:id" element={<Dashboard />} />
//           <Route path="/students" element={<Students />} />
//           <Route path="/incidents/:id" element={<Incidents />} />

//         </Route>

//       </Routes>
//     </BrowserRouter>
//   );
// }

// export default App;









import { BrowserRouter, Routes, Route } from "react-router-dom";

import Login from "./pages/login/Login";
import Dashboard from "./pages/Dashboard/Dashboard";
import Students from "./pages/Student/Student";
import Incidents from "./pages/Incident/Incident";

import ProtectedRoute from "./components/ProtectedRoute";

function App() {
  return (
    <BrowserRouter>
      <Routes>

        {/* ⭐ أول صفحة = Login */}
        <Route path="/" element={<Login />} />
        <Route path="/login" element={<Login />} />

        {/* Protected Routes */}
        <Route element={<ProtectedRoute />}>

          <Route path="/dashboard/:id" element={<Dashboard />} />
          <Route path="/students" element={<Students />} />
          <Route path="/incidents/:id" element={<Incidents />} />

        </Route>

      </Routes>
    </BrowserRouter>
  );
}

export default App;