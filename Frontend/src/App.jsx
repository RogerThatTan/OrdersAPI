import React, { useCallback, useEffect, useState } from 'react';

const API_URL =
  import.meta.env.VITE_API_URL ?? 'https://localhost:7069/api/orders';

function App() {
  const [orders, setOrders] = useState([]);
  const [status, setStatus] = useState('Loading orders...');
  const [error, setError] = useState('');

  const loadOrders = useCallback(async () => {
    setStatus('Loading orders...');
    setError('');

    try {
      const response = await fetch(API_URL);

      if (!response.ok) {
        throw new Error(
          `API returned ${response.status} ${response.statusText}`,
        );
      }

      const data = await response.json();
      setOrders(data);
      setStatus(`Last updated ${new Date().toLocaleTimeString()}`);
    } catch (requestError) {
      setError(
        `${requestError.message}. Make sure the API is running at ${API_URL}.`,
      );
      setStatus('Could not load orders');
    }
  }, []);

  useEffect(() => {
    loadOrders();
  }, [loadOrders]);

  return (
    <main className="page-shell">
      <section className="hero">
        <p className="eyebrow">Frontend API test</p>
        <h1>Orders API Explorer</h1>
        <p className="intro">
          A minimal React page that reads orders from{' '}
          <code>GET /api/orders</code>.
        </p>
        <div className="api-url">{API_URL}</div>
      </section>

      <section className="panel" aria-live="polite">
        <div className="panel-header">
          <div>
            <p className="section-label">Response</p>
            <h2>Orders</h2>
          </div>
          <button type="button" onClick={loadOrders}>
            Refresh
          </button>
        </div>

        <p className={error ? 'status error' : 'status'}>{status}</p>

        {error ? (
          <div className="error-box">{error}</div>
        ) : orders.length === 0 ? (
          <div className="empty-state">
            <strong>No orders yet</strong>
            <span>The API returned an empty list.</span>
          </div>
        ) : (
          <div className="orders-list">
            {orders.map((order) => (
              <article className="order-card" key={order.id}>
                <div className="order-heading">
                  <strong>Order #{order.id}</strong>
                  <span>{order.items.length} item(s)</span>
                </div>
                <pre>{JSON.stringify(order, null, 2)}</pre>
              </article>
            ))}
          </div>
        )}
      </section>
    </main>
  );
}

export default App;
