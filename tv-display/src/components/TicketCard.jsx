import React from 'react';

// Privacy helpers — mask sensitive data shown on public TV display
function maskLicensePlate(plate) {
  if (!plate) return '';
  const parts = plate.trim().split(' ');
  if (parts.length < 2) return plate;
  const num = parts[1];
  const maskedNum = num[0] + '*'.repeat(Math.max(1, num.length - 1));
  return `${parts[0]} ${maskedNum} ${parts[2] || ''}`.trim();
}

function maskCustomerName(name) {
  if (!name || name === 'Diisi oleh SA di WAB') return 'Pelanggan Walk-In';
  const parts = name.trim().split(' ');
  if (parts.length === 1) return parts[0];
  return `${parts[0]} ${parts[1][0]}.`;
}

function resolveStatus(status) {
  const s = String(status).toLowerCase();
  if (s === 'checkedin' || s === '0') return { label: 'Check In', color: '#0284c7' };
  if (['inspected', 'assignedtostall', 'inservice', 'pendingadditionalapproval', '1', '2', '3', '4'].includes(s))
    return { label: 'Dikerjakan', color: '#16a34a' };
  if (['servicecompleted', 'prehandoverready', 'handovercompleted', '5', '6', '7'].includes(s))
    return { label: 'Selesai', color: '#7e22ce' };
  if (s === 'checkedout' || s === '8') return { label: 'Check-Out', color: '#64748b' };
  return { label: 'Dikerjakan', color: '#16a34a' };
}

function getVehicleImage(vehicleModel) {
  if (!vehicleModel) return '/mobil_szk.png';
  const model = vehicleModel.toLowerCase().replace(/[^a-z0-9]/g, '');
  if (model.includes('xl7')) return '/xl7.png';
  if (model.includes('ertiga')) return '/ertiga.png';
  if (model.includes('baleno')) return '/baleno.png';
  if (model.includes('jimny')) return '/jimny.png';
  if (model.includes('ignis')) return '/ignis.png';
  if (model.includes('grandvitara') || (model.includes('vitara') && !model.includes('evitara'))) return '/grandvitara.png';
  if (model.includes('evitara')) return '/evitara.png';
  if (model.includes('fronx')) return '/fronx.png';
  if (model.includes('scross') || model.includes('sx4')) return '/scross.png';
  if (model.includes('spresso') || model.includes('presso')) return '/s-presso.png';
  if (model.includes('apv')) return '/apv.png';
  if (model.includes('carry')) return '/carry.png';
  return '/mobil_szk.png';
}

const TIME_SLOTS = ['07:00', '08:00', '09:00', '10:00', '11:00', '12:00', '13:00', '14:00', '15:00', '16:00', '17:00'];

function getHourSlot(checkInTime) {
  if (!checkInTime) return '08:00';
  const hour = new Date(checkInTime).getHours();
  const formatted = `${hour.toString().padStart(2, '0')}:00`;
  return TIME_SLOTS.includes(formatted) ? formatted : '08:00';
}

export default function TicketCard({ ticket, rowIndex, isStretch = true }) {
  const { label: statusLabel, color: statusColor } = resolveStatus(ticket.status);
  const isOverdue = !['servicecompleted', 'prehandoverready', 'handovercompleted', 'checkedout']
    .includes(String(ticket.status).toLowerCase()) &&
    (ticket.isOverdueWithForemanExtension || ticket.foremanExtraMinutes > 0);

  const startSlot = getHourSlot(ticket.checkInTime);
  const activeSlot = startSlot;
  const startIdx = TIME_SLOTS.indexOf(startSlot);
  const activeIdx = TIME_SLOTS.indexOf(activeSlot);
  const colCount = TIME_SLOTS.length;

  const rowBg = isOverdue ? '#fdf2f8' : (rowIndex % 2 === 0 ? '#ffffff' : '#f8fafc');
  const accentColor = isOverdue ? '#ec4899' : '#0f172a';
  const trackColor = isOverdue ? '#ec4899' : statusColor;

  return (
    <div style={{
      display: 'grid',
      gridTemplateColumns: `280px repeat(${colCount}, minmax(90px, 1fr))`,
      borderBottom: '1px solid #e2e8f0',
      background: rowBg,
      alignItems: 'center',
      flex: isStretch ? 1 : 'none',
      height: isStretch ? 'auto' : '92px',
      minHeight: isStretch ? 0 : '92px',
      position: 'relative',
    }}>
      {/* Left column: customer & vehicle info */}
      <div style={{
        padding: '0.75rem 1rem',
        borderRight: '1px solid #e2e8f0',
        borderLeft: `5px solid ${accentColor}`,
        ...(isOverdue ? { animation: 'edgePulse 2s ease-in-out infinite' } : {}),
      }}>
        <div style={{ display: 'flex', alignItems: 'center', gap: '0.5rem', marginBottom: '0.25rem' }}>
          {ticket.queueNumber && (
            <span style={{
              background: '#0f172a', color: '#fff', padding: '2px 7px', borderRadius: '4px',
              fontWeight: 800, fontSize: '0.8rem', fontFamily: "'Courier New', monospace",
              letterSpacing: '0.5px', boxShadow: '0 1px 2px rgba(0,0,0,0.2)',
            }}>
              {ticket.queueNumber}
            </span>
          )}
          <span style={{ fontWeight: 700, fontSize: '1.02rem', color: '#0f172a', letterSpacing: '0.3px' }}>
            {maskLicensePlate(ticket.licensePlate)}
          </span>
        </div>
        <div style={{ fontWeight: 600, fontSize: '0.85rem', color: '#334155' }}>
          {maskCustomerName(ticket.customerName)}
        </div>
        <div style={{ fontSize: '0.75rem', color: '#64748b', marginTop: '1px' }}>
          {ticket.vehicleModel} <span style={{ opacity: 0.5 }}>·</span>{' '}
          <span style={{ fontWeight: 600, color: '#0369a1' }}>{ticket.stallName || 'Penerimaan'}</span>
        </div>
        {isOverdue && (
          <div style={{
            display: 'inline-flex', alignItems: 'center', gap: '3px',
            fontSize: '0.68rem', color: '#fff', fontWeight: 700,
            marginTop: '4px', background: '#ec4899', padding: '1px 6px', borderRadius: '4px',
          }}>
            ⏱ +{ticket.foremanExtraMinutes} menit tambahan
          </div>
        )}
      </div>

      {/* Faint base track running behind all hour columns — sits lower so the car can float above it */}
      <div style={{
        position: 'absolute',
        left: '280px', right: 0, top: '68px',
        height: '3px',
        background: '#eef2f7',
        zIndex: 0,
      }} />

      {/* Filled portion of the track: FULL width of every passed/active column */}
      {startIdx >= 0 && activeIdx >= 0 && (
        <div style={{
          position: 'absolute',
          left: `calc(280px + (100% - 280px) * ${startIdx / colCount})`,
          width: `calc((100% - 280px) * ${(activeIdx - startIdx + 1) / colCount})`,
          top: '68px',
          height: '3px',
          background: trackColor,
          zIndex: 0,
        }} />
      )}

      {/* Hour slot columns */}
      {TIME_SLOTS.map((slot, idx) => {
        const isPassed = idx >= startIdx && idx < activeIdx;
        const isActive = idx === activeIdx;
        return (
          <div
            key={slot}
            style={{
              padding: '0.5rem 0.25rem',
              display: 'flex',
              flexDirection: 'column',
              alignItems: 'center',
              justifyContent: 'flex-start',
              height: '100%',
              position: 'relative',
              zIndex: 1,
            }}
          >
            {isActive ? (
              <div style={{ textAlign: 'center', width: '100%', padding: '0 0.25rem' }}>
                <div style={{
                  width: '76px', height: '76px', margin: '0 auto',
                  display: 'flex', alignItems: 'center', justifyContent: 'center',
                  filter: 'drop-shadow(0 3px 4px rgba(0,0,0,0.18))',
                  transform: 'translateY(2px)',
                }}>
                  <img
                    src={getVehicleImage(ticket.vehicleModel)}
                    alt={ticket.vehicleModel || "Suzuki Vehicle"}
                    style={{ width: '100%', height: '100%', objectFit: 'contain' }}
                    onError={e => { e.target.src = '/mobil_szk.png'; }}
                  />
                </div>
                <div style={{
                  marginTop: '2px', display: 'inline-flex', alignItems: 'center', gap: '3px',
                  background: statusColor, color: '#fff', padding: '2px 6px', borderRadius: '10px',
                  fontSize: '0.62rem', fontWeight: 700, textAlign: 'center',
                }}>
                  <span style={{ width: '5px', height: '5px', borderRadius: '50%', background: '#fff', display: 'inline-block' }} />
                  {statusLabel}
                </div>
              </div>
            ) : isPassed ? (
              <span style={{
                marginTop: '61px',
                width: '10px', height: '10px', borderRadius: '50%',
                background: trackColor, display: 'inline-block',
                boxShadow: '0 0 0 3px #fff',
              }} />
            ) : (
              <span style={{
                marginTop: '63px',
                width: '7px', height: '7px', borderRadius: '50%',
                background: '#e2e8f0', display: 'inline-block',
                boxShadow: '0 0 0 3px #fff',
              }} />
            )}
          </div>
        );
      })}

      <style>{`
        @keyframes edgePulse {
          0%, 100% { border-left-color: #ec4899; }
          50% { border-left-color: #f9a8d4; }
        }
      `}</style>
    </div>
  );
}

// Export TIME_SLOTS so StatusBoard can reuse them without re-defining
export { TIME_SLOTS };