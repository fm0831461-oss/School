// import Navbar from "./Navbar";

// function Layout({ children }) {
//   return (
//     <div style={{ background: "#f5f7fb", minHeight: "100vh" }}>
//       <Navbar />

//       <div style={{ padding: 20, maxWidth: 1200, margin: "auto" }}>
//         {children}
//       </div>
//     </div>
//   );
// }

// export default Layout;








import Navbar from "./Navbar";
import "./Layout.css";

function Layout({ children }) {
  return (
    <div className="layout">
      <Navbar />

      <main className="content">
        {children}
      </main>
    </div>
  );
}

export default Layout;