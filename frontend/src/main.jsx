import React, { useEffect, useState } from 'react';
import { createRoot } from 'react-dom/client';
import './style.css';

const API = import.meta.env.VITE_API_BASE_URL || '';

function App() {
  const [items, setItems] = useState([]);
  const [error, setError] = useState('');
  const [form, setForm] = useState({ applicantName: '', product: 'Commercial Property', requestedAmount: '' });
  const [saving, setSaving] = useState(false);

  async function load() {
    try {
      const response = await fetch(`${API}/api/applications`);
      if (!response.ok) throw new Error(`API returned ${response.status}`);
      setItems(await response.json());
      setError('');
    } catch (e) { setError(`Could not load applications: ${e.message}`); }
  }

  useEffect(() => { load(); }, []);

  async function submit(e) {
    e.preventDefault();
    setSaving(true);
    try {
      const response = await fetch(`${API}/api/applications`, {
        method: 'POST', headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ ...form, requestedAmount: Number(form.requestedAmount), status: 'Submitted' })
      });
      if (!response.ok) throw new Error((await response.json()).message || `API returned ${response.status}`);
      setForm({ applicantName: '', product: 'Commercial Property', requestedAmount: '' });
      await load();
    } catch (e) { setError(`Could not save application: ${e.message}`); }
    finally { setSaving(false); }
  }

  return <main className="shell">
    <header><div className="eyebrow">ADGO • UNDERWRITING</div><h1>Underwriting Workbench</h1>
      <p>Sample application intake and review workspace</p></header>
    <section className="stats">
      <div><span>Total applications</span><strong>{items.length}</strong></div>
      <div><span>Submitted</span><strong>{items.filter(x => x.status === 'Submitted').length}</strong></div>
      <div><span>In review</span><strong>{items.filter(x => x.status === 'In Review').length}</strong></div>
    </section>
    <section className="panel">
      <div className="section-heading"><div><h2>Applications</h2><p>Records stored in PostgreSQL through the ASP.NET Core API.</p></div>
        <button className="secondary" onClick={load}>Refresh</button></div>
      {error && <div className="error">{error}</div>}
      <div className="table-wrap"><table><thead><tr><th>ID</th><th>Applicant</th><th>Product</th><th>Requested amount</th><th>Status</th></tr></thead>
        <tbody>{items.map(x => <tr key={x.id}><td>UW-{String(x.id).padStart(4, '0')}</td><td>{x.applicantName}</td><td>{x.product}</td><td>{new Intl.NumberFormat('en-IN', { style: 'currency', currency: 'INR', maximumFractionDigits: 0 }).format(x.requestedAmount)}</td><td><span className="status">{x.status}</span></td></tr>)}
        {!items.length && <tr><td colSpan="5" className="empty">No applications yet.</td></tr>}</tbody></table></div>
    </section>
    <section className="panel form-panel">
      <h2>Create application</h2><p>Submit a new underwriting request.</p>
      <form onSubmit={submit}>
        <label>Applicant name<input required value={form.applicantName} onChange={e => setForm({...form, applicantName:e.target.value})} placeholder="e.g. Asha Sharma" /></label>
        <label>Product<select value={form.product} onChange={e => setForm({...form, product:e.target.value})}><option>Commercial Property</option><option>Business Loan</option><option>Professional Indemnity</option><option>Cyber Insurance</option></select></label>
        <label>Requested amount (INR)<input required min="1" type="number" value={form.requestedAmount} onChange={e => setForm({...form, requestedAmount:e.target.value})} placeholder="250000" /></label>
        <button disabled={saving}>{saving ? 'Saving…' : 'Create application'}</button>
      </form>
    </section>
    <footer>Learning project • React + ASP.NET Core + PostgreSQL + Minikube</footer>
  </main>;
}
createRoot(document.getElementById('root')).render(<App />);
