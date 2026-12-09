import { useAuth0 } from '@auth0/auth0-react';

function App() {
  const { isLoading, error, isAuthenticated, user, loginWithRedirect, logout } = useAuth0();

  if (isLoading) return <p>Loading...</p>;
  if (error) return <p>Auth error: {error.message}</p>;

  return isAuthenticated ? (
    <div>
      <p>Logged in as {user?.email}</p>
      <button onClick={() => logout({ logoutParams: { returnTo: window.location.origin } })}>
        Log out
      </button>
    </div>
  ) : (
    <button onClick={() => loginWithRedirect()}>Log in</button>
  );
}

export default App;