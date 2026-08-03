import React, { useState } from 'react';
import { X, Camera } from 'lucide-react';

export default function DamageLoggerModal({ isOpen, onClose, onSave, context }) {
  const [type, setType] = useState('Scratch');
  const [severity, setSeverity] = useState('Low');
  const [notes, setNotes] = useState('');

  if (!isOpen) return null;

  const handleSave = () => {
    onSave({
      type,
      severity,
      notes,
      part: context?.part || 'Custom Point'
    });
    // Reset
    setType('Scratch');
    setSeverity('Low');
    setNotes('');
  };

  return (
    <div style={{
      position: 'fixed',
      top: 0, left: 0, right: 0, bottom: 0,
      background: 'rgba(0,35,90,0.4)',
      backdropFilter: 'blur(4px)',
      display: 'flex',
      alignItems: 'center',
      justifyContent: 'center',
      zIndex: 1000
    }}>
      <div className="glass-panel" style={{
        width: '100%',
        maxWidth: '400px',
        background: 'white',
        borderRadius: '16px',
        padding: '2rem',
        boxShadow: '0 25px 50px -12px rgba(0, 0, 0, 0.25)',
        animation: 'slideUp 0.3s ease-out'
      }}>
        <div className="flex justify-between items-center" style={{ marginBottom: '1.5rem' }}>
          <div>
            <h3 className="title" style={{ fontSize: '1.25rem', margin: 0 }}>Log Damage</h3>
            <div className="subtitle" style={{ color: 'var(--sz-blue-500)', fontWeight: 600 }}>{context?.part || 'Custom Point'}</div>
          </div>
          <button onClick={onClose} style={{ background: 'none', border: 'none', cursor: 'pointer', color: 'var(--text-muted)' }}>
            <X size={24} />
          </button>
        </div>

        <div className="flex flex-col gap-4">
          <div>
            <label>Damage Type</label>
            <div style={{ display: 'grid', gridTemplateColumns: '1fr 1fr', gap: '0.5rem' }}>
              {['Scratch', 'Dent', 'Crack', 'Paint'].map(t => (
                <button 
                  key={t}
                  onClick={() => setType(t)}
                  style={{
                    padding: '0.75rem',
                    borderRadius: '8px',
                    border: `1px solid ${type === t ? 'var(--sz-blue-500)' : 'var(--border-light)'}`,
                    background: type === t ? 'rgba(0,84,166,0.05)' : 'white',
                    color: type === t ? 'var(--sz-blue-700)' : 'var(--text-main)',
                    fontWeight: type === t ? 600 : 400,
                    cursor: 'pointer',
                    transition: 'all 0.2s'
                  }}
                >
                  {t}
                </button>
              ))}
            </div>
          </div>

          <div>
            <label>Severity</label>
            <div className="flex gap-2">
              {['Low', 'Medium', 'High'].map(s => (
                <button
                  key={s}
                  onClick={() => setSeverity(s)}
                  style={{
                    flex: 1,
                    padding: '0.5rem',
                    borderRadius: '8px',
                    border: `1px solid ${severity === s ? 'var(--sz-blue-500)' : 'var(--border-light)'}`,
                    background: severity === s ? 'var(--sz-blue-700)' : 'white',
                    color: severity === s ? 'white' : 'var(--text-main)',
                    fontWeight: severity === s ? 600 : 400,
                    cursor: 'pointer',
                    transition: 'all 0.2s'
                  }}
                >
                  {s}
                </button>
              ))}
            </div>
          </div>

          <div>
            <label>Photo (Optional)</label>
            <button style={{
              width: '100%',
              padding: '1.5rem',
              borderRadius: '8px',
              border: '2px dashed var(--border-light)',
              background: '#f8fafc',
              display: 'flex',
              flexDirection: 'column',
              alignItems: 'center',
              gap: '0.5rem',
              color: 'var(--text-muted)',
              cursor: 'pointer'
            }}>
              <Camera size={24} />
              <span style={{ fontSize: '0.85rem' }}>Tap to capture</span>
            </button>
          </div>

          <div>
            <label>Notes</label>
            <textarea 
              className="input-field" 
              rows="3" 
              placeholder="Add details about the damage..."
              value={notes}
              onChange={e => setNotes(e.target.value)}
              style={{ resize: 'none' }}
            />
          </div>

          <div className="flex gap-3" style={{ marginTop: '1rem' }}>
            <button className="btn btn-outline" style={{ flex: 1 }} onClick={onClose}>Cancel</button>
            <button className="btn btn-primary" style={{ flex: 2 }} onClick={handleSave}>Save Record</button>
          </div>
        </div>
      </div>
    </div>
  );
}
