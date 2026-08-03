import React from 'react';
import { AlertCircle, Trash2, ShieldCheck, Wrench } from 'lucide-react';

export default function InspectionSummary({ damages, onRemoveDamage, onDamageClick }) {
  const getDamageIcon = (type) => {
    switch(type) {
      case 'Scratch': return <span style={{ color: 'var(--dmg-scratch)' }}>〰️</span>;
      case 'Dent': return <span style={{ color: 'var(--dmg-dent)' }}>💥</span>;
      case 'Crack': return <span style={{ color: 'var(--dmg-crack)' }}>⚡</span>;
      case 'Paint': return <span style={{ color: 'var(--dmg-paint)' }}>🎨</span>;
      default: return <AlertCircle size={16} />;
    }
  };

  const getDamageColor = (type) => {
    switch(type) {
      case 'Scratch': return 'var(--dmg-scratch)';
      case 'Dent': return 'var(--dmg-dent)';
      case 'Crack': return 'var(--dmg-crack)';
      case 'Paint': return 'var(--dmg-paint)';
      default: return 'var(--sz-blue-500)';
    }
  };

  // Group damages by part
  const groupedDamages = damages.reduce((acc, damage) => {
    if (!acc[damage.part]) acc[damage.part] = [];
    acc[damage.part].push(damage);
    return acc;
  }, {});

  return (
    <aside className="sidebar glass-panel" style={{ margin: '1rem', borderRadius: '16px', height: 'calc(100vh - 70px - 2rem)', padding: '1.5rem', boxShadow: 'var(--shadow-lg)' }}>
      <div className="flex items-center gap-3" style={{ marginBottom: '1.5rem', borderBottom: '1px solid var(--border-light)', paddingBottom: '1rem' }}>
        <div style={{ background: 'var(--sz-blue-100)', padding: '0.5rem', borderRadius: '8px', color: 'var(--sz-blue-700)' }}>
          <ShieldCheck size={24} />
        </div>
        <div>
          <h2 className="title" style={{ fontSize: '1.2rem', margin: 0 }}>Inspection Summary</h2>
          <div className="subtitle" style={{ fontSize: '0.8rem' }}>{damages.length} issues found</div>
        </div>
      </div>

      <div style={{ flex: 1, overflowY: 'auto', paddingRight: '0.5rem' }}>
        {damages.length === 0 ? (
          <div style={{ textAlign: 'center', padding: '3rem 1rem', color: 'var(--text-muted)' }}>
            <div style={{ background: '#f1f5f9', width: 64, height: 64, borderRadius: '50%', display: 'flex', alignItems: 'center', justifyContent: 'center', margin: '0 auto 1rem' }}>
              <Wrench size={32} color="#94a3b8" />
            </div>
            <p style={{ fontWeight: 500 }}>No damage recorded.</p>
            <p style={{ fontSize: '0.85rem' }}>Click a hotspot (+) on the vehicle to add an issue.</p>
          </div>
        ) : (
          <div className="flex flex-col gap-6">
            {Object.keys(groupedDamages).map(partName => (
              <div key={partName}>
                <h3 style={{ fontSize: '0.9rem', color: 'var(--text-muted)', borderBottom: '1px solid var(--border-light)', paddingBottom: '0.5rem', marginBottom: '0.75rem', textTransform: 'uppercase', letterSpacing: '0.5px' }}>
                  {partName}
                </h3>
                
                <div className="flex flex-col gap-3">
                  {groupedDamages[partName].map(damage => (
                    <div 
                      key={damage.id} 
                      onClick={() => onDamageClick && onDamageClick(damage)}
                      style={{ 
                        padding: '1rem', 
                        borderRadius: '12px', 
                        border: `1px solid ${getDamageColor(damage.type)}`,
                        borderLeft: `4px solid ${getDamageColor(damage.type)}`,
                        background: 'white',
                        boxShadow: 'var(--shadow-sm)',
                        transition: 'transform 0.2s ease, box-shadow 0.2s ease',
                        position: 'relative',
                        cursor: 'pointer'
                      }}
                      onMouseOver={(e) => {
                        e.currentTarget.style.transform = 'translateY(-2px)';
                        e.currentTarget.style.boxShadow = 'var(--shadow-md)';
                      }}
                      onMouseOut={(e) => {
                        e.currentTarget.style.transform = 'translateY(0)';
                        e.currentTarget.style.boxShadow = 'var(--shadow-sm)';
                      }}
                    >
                      <div className="flex justify-between items-start" style={{ marginBottom: '0.5rem' }}>
                        <div className="flex items-center gap-2">
                          {getDamageIcon(damage.type)}
                          <span style={{ fontWeight: 600, fontSize: '0.9rem', color: 'var(--text-main)' }}>{damage.type}</span>
                          <span style={{ 
                            fontSize: '0.7rem', 
                            padding: '2px 6px', 
                            borderRadius: '12px', 
                            background: '#f1f5f9', 
                            color: 'var(--text-muted)',
                            textTransform: 'uppercase',
                            fontWeight: 700
                          }}>
                            {damage.severity}
                          </span>
                        </div>
                        <button 
                          onClick={(e) => {
                            e.stopPropagation();
                            onRemoveDamage(damage.id);
                          }}
                          style={{ background: 'none', border: 'none', cursor: 'pointer', color: '#cbd5e1', padding: '4px' }}
                          onMouseOver={(e) => e.currentTarget.style.color = 'var(--sz-red)'}
                          onMouseOut={(e) => e.currentTarget.style.color = '#cbd5e1'}
                        >
                          <Trash2 size={16} />
                        </button>
                      </div>
                      {damage.notes && (
                        <div style={{ fontSize: '0.8rem', color: 'var(--text-muted)', fontStyle: 'italic' }}>
                          "{damage.notes}"
                        </div>
                      )}
                    </div>
                  ))}
                </div>
              </div>
            ))}
          </div>
        )}
      </div>
      
      <div style={{ marginTop: '1.5rem', paddingTop: '1rem', borderTop: '1px solid var(--border-light)' }}>
        <button className="btn btn-primary" style={{ width: '100%', padding: '0.75rem', fontSize: '1rem', borderRadius: '12px', background: 'linear-gradient(135deg, var(--sz-blue-700), var(--sz-blue-900))', boxShadow: '0 4px 12px rgba(0, 35, 90, 0.3)' }}>
          Finalize Inspection
        </button>
      </div>
    </aside>
  );
}
