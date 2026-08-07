import React from 'react';
import TicketCard, { TIME_SLOTS } from './TicketCard';

export default function StatusBoard({ tickets }) {
  if (tickets.length === 0) {
    return (
      <div style={{
        padding: '4rem 2rem',
        textAlign: 'center',
        background: '#f8fafc',
        borderRadius: '16px',
        border: '1px solid #e2e8f0',
      }}>
        <div style={{ fontSize: '2.5rem', marginBottom: '0.75rem' }}>🔧</div>
        <div style={{ color: '#475569', fontSize: '1.15rem', fontWeight: 600 }}>
          Belum ada kendaraan yang masuk di bengkel hari ini.
        </div>
      </div>
    );
  }

  return (
    <div style={{
      display: 'flex',
      flexDirection: 'column',
      background: '#fff',
      borderRadius: '16px',
      border: '1px solid #cbd5e1',
      boxShadow: '0 4px 24px rgba(15, 23, 42, 0.08)',
      overflow: 'hidden',
    }}>

      {/* Header row */}
      <div style={{
        flexShrink: 0,
        display: 'grid',
        gridTemplateColumns: `280px repeat(${TIME_SLOTS.length}, minmax(90px, 1fr))`,
        background: '#0f172a',
        color: '#fff',
        fontWeight: 700,
        fontSize: '0.85rem',
        textAlign: 'center',
        borderBottom: '2px solid #000',
      }}>
        <div style={{ padding: '0.75rem 1rem', textAlign: 'left', borderRight: '1px solid #334155' }}>
          DATA CUSTOMER & KENDARAAN
        </div>
        {TIME_SLOTS.map(slot => (
          <div key={slot} style={{ padding: '0.75rem 0.25rem', borderRight: '1px solid #334155', letterSpacing: '0.5px' }}>
            {slot}
          </div>
        ))}
      </div>

      {/* Ticket rows */}
      <div style={{ display: 'flex', flexDirection: 'column', overflow: 'hidden' }}>
        {tickets.map((ticket, index) => (
          <TicketCard key={ticket.ticketId || index} ticket={ticket} rowIndex={index} />
        ))}
      </div>
    </div>
  );
}