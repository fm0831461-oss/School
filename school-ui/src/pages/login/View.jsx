function LoginView({
  phone,
  password,
  setPhone,
  setPassword,
  handleLogin
}) {
  return (
    <div className="login-container">

      <div className="login-card">

        <h2 className="title">Login</h2>

        <input
          className="input"
          placeholder="Phone"
          value={phone}
          onChange={(e) => setPhone(e.target.value)}
        />

        <input
          className="input"
          type="password"
          placeholder="Password"
          value={password}
          onChange={(e) => setPassword(e.target.value)}
        />

        <button className="btn" onClick={handleLogin}>
          Login
        </button>

      </div>

    </div>
  );
}

export default LoginView;