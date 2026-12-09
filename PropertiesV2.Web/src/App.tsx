import { useEffect, useState } from 'react';
import { useAuth0 } from '@auth0/auth0-react';

interface Property {
  propertyId: number;
  propertyName: string | null;
  address: string;
  price: number;
  description: string | null;
}

const apiUrl = import.meta.env.VITE_API_URL;

function App() {
  const { isLoading, error, isAuthenticated, user, loginWithRedirect, logout, getAccessTokenSilently } = useAuth0();
  const [properties, setProperties] = useState<Property[]>([]);
  const [loadError, setLoadError] = useState<string | null>(null);

  useEffect(() => {
    if (!isAuthenticated) return;

    const loadProperties = async () => {
      try {
        const token = await getAccessTokenSilently();
        const response = await fetch(`${apiUrl}/api/properties`, {
          headers: { Authorization: `Bearer ${token}` },
        });
        if (!response.ok) throw new Error(`API returned ${response.status}`);
        setProperties(await response.json());
      } catch (e) {
        setLoadError(e instanceof Error ? e.message : 'Failed to load properties');
      }
    };

    loadProperties();
  }, [isAuthenticated, getAccessTokenSilently]);

  if (isLoading) return <p>Loading...</p>;
  if (error) return <p>Auth error: {error.message}</p>;

  if (!isAuthenticated) {
    return <button onClick={() => loginWithRedirect()}>Log in</button>;
  }

  return (
    <div>
      <p>Logged in as {user?.email}</p>
      <button onClick={() => logout({ logoutParams: { returnTo: window.location.origin } })}>
        Log out
      </button>

      <h2>Properties</h2>
      {loadError && <p>Could not load properties: {loadError}</p>}
      <ul>
        {properties.map((p) => (
          <li key={p.propertyId}>
          {p.propertyName && <strong>{p.propertyName}, </strong>}
          {p.address}, {p.price.toLocaleString('en-AU', { style: 'currency', currency: 'AUD' })}
        </li>
        ))}
      </ul>
    </div>
  );
}

export default App;