import React, { useState, useRef, useEffect, useMemo } from 'react';
import { Plus } from 'lucide-react';

export default function VehicleInspector({ onPartClick, damages, focusFrame }) {
  const [currentFrame, setCurrentFrame] = useState(0); // 0 to 35
  const [isDragging, setIsDragging] = useState(false);
  const containerRef = useRef(null);
  const dragStartX = useRef(0);
  
  // Real Suzuki XL7 sequence has 36 frames
  const TOTAL_FRAMES = 36;

  // React to focusFrame changes from the sidebar
  useEffect(() => {
    if (focusFrame && focusFrame.frame !== undefined) {
      setCurrentFrame(focusFrame.frame);
    }
  }, [focusFrame]);

  // The downloaded exact Suzuki Caribbean XL7 images
  const images = useMemo(() => {
    return Array.from({ length: TOTAL_FRAMES }).map((_, i) => {
      // The script saved them as 01.jpg, 02.jpg, ... 36.jpg
      const padIndex = String(i + 1).padStart(2, '0');
      return `/xl7/${padIndex}.jpg`;
    });
  }, []);

  // Preload all 36 images for perfectly smooth scrolling
  useEffect(() => {
    images.forEach(src => {
      const img = new Image();
      img.src = src;
    });
  }, [images]);

  // Helper to check if current frame is within a range (handles wrapping 35->0)
  const isVisible = (start, end) => {
    if (start <= end) {
      return currentFrame >= start && currentFrame <= end;
    } else {
      // Wrapping around (e.g. 33 to 4)
      return currentFrame >= start || currentFrame <= end;
    }
  };

  // We no longer need static hotspots! The user can click anywhere on the image.
  // The damages array will now store { x, y, frame, type, severity, notes }.

  // Turntable Drag Logic
  const handlePointerDown = (e) => {
    setIsDragging(true);
    dragStartX.current = e.clientX || (e.touches && e.touches[0].clientX);
  };

  const handlePointerMove = (e) => {
    if (!isDragging) return;
    
    const clientX = e.clientX || (e.touches && e.touches[0].clientX);
    const deltaX = clientX - dragStartX.current;
    
    // High sensitivity for 36 frames: 10 pixels per frame
    const pixelsPerFrame = 10;
    
    if (Math.abs(deltaX) > pixelsPerFrame) {
      const framesToMove = Math.floor(deltaX / pixelsPerFrame);
      
      let newFrame = (currentFrame - framesToMove) % TOTAL_FRAMES;
      if (newFrame < 0) newFrame += TOTAL_FRAMES;
      
      setCurrentFrame(newFrame);
      dragStartX.current = clientX; // Reset start position
    }
  };

  const handlePointerUp = () => {
    setIsDragging(false);
  };

  const handleDoubleClick = (e) => {
    if (!containerRef.current) return;
    
    // For mobile, e.clientX might not exist on double tap depending on the event fired,
    // but React's onDoubleClick synthetic event normalizes this for most mobile browsers.
    const clientX = e.clientX || (e.changedTouches && e.changedTouches[0].clientX);
    const clientY = e.clientY || (e.changedTouches && e.changedTouches[0].clientY);
    
    if (clientX === undefined || clientY === undefined) return;

    const rect = containerRef.current.getBoundingClientRect();
    const xPercent = ((clientX - rect.left) / rect.width) * 100;
    const yPercent = ((clientY - rect.top) / rect.height) * 100;
    
    onPartClick({ 
      part: `Custom Point (${Math.round(xPercent)}%, ${Math.round(yPercent)}%)`,
      x: xPercent, 
      y: yPercent, 
      frame: currentFrame 
    });
  };

  return (
    <div style={{ flex: 1, display: 'flex', flexDirection: 'column', position: 'relative', minHeight: '500px', padding: '1rem' }}>
      <div style={{ marginBottom: '1rem', textAlign: 'center' }}>
        <h2 className="title" style={{ color: 'var(--sz-blue-900)' }}>True 360 XL7 Viewer</h2>
        <p className="subtitle">Drag left or right to seamlessly rotate the vehicle. Double-click to log damage.</p>
      </div>

      <div 
        ref={containerRef}
        onMouseDown={handlePointerDown}
        onMouseMove={handlePointerMove}
        onMouseUp={handlePointerUp}
        onMouseLeave={handlePointerUp}
        onTouchStart={handlePointerDown}
        onTouchMove={handlePointerMove}
        onTouchEnd={handlePointerUp}
        onDoubleClick={handleDoubleClick}
        style={{ 
          flex: 1,
          background: 'var(--sz-gray-100)',
          borderRadius: '24px',
          boxShadow: 'var(--shadow-glass)',
          position: 'relative',
          overflow: 'hidden',
          cursor: isDragging ? 'grabbing' : 'grab',
          touchAction: 'none', // Prevent scrolling while rotating
          userSelect: 'none', // Prevent the blue block text selection on double-click
          WebkitUserSelect: 'none', // For Safari/iOS
          MozUserSelect: 'none', // For Firefox
          msUserSelect: 'none' // For Edge/IE
        }}
      >
        {/* Render all 36 photos. Only the current frame is visible to prevent flashing */}
        {images.map((src, index) => (
          <img 
            key={index}
            src={src} 
            alt={`Car Angle ${index}`}
            style={{
              position: 'absolute',
              top: '50%',
              left: '50%',
              transform: 'translate(-50%, -50%)',
              width: '100%',
              height: '100%',
              objectFit: 'contain', // Prevent cropping of the beautiful car
              opacity: currentFrame === index ? 1 : 0,
              pointerEvents: 'none',
              // No transition here so the 36-frame drag feels instantaneous and perfectly smooth
            }}
          />
        ))}

        {/* Dynamic User-Logged Damages */}
        {damages.map((d, index) => {
          if (!d.x || !d.y || d.frame === undefined) return null;
          
          // Calculate if this damage is visible on the current frame
          const frameDiff = Math.abs(currentFrame - d.frame);
          const wrappedDiff = Math.min(frameDiff, TOTAL_FRAMES - frameDiff);
          
          // Only show markers if the car is exactly on the frame where it was logged
          if (wrappedDiff === 0) {
            // Bright Green/Blue based on severity
            const pinColor = d.severity === 'High' ? 'rgba(239, 68, 68, 0.9)' : 
                             d.severity === 'Medium' ? 'rgba(245, 158, 11, 0.9)' : 
                             'rgba(16, 185, 129, 0.9)'; // Green for low severity

            return (
              <button
                key={d.id || index}
                className="hotspot-btn damaged"
                style={{
                  position: 'absolute',
                  top: `${d.y}%`,
                  left: `${d.x}%`,
                  pointerEvents: 'none' // Prevent clicking again
                }}
              >
                <div className="hotspot-icon" style={{ background: pinColor, borderColor: 'white' }}>
                  <Plus size={20} strokeWidth={3} />
                </div>
                <div className="hotspot-label">{d.type} ({d.severity})</div>
              </button>
            );
          }
          return null;
        })}
      </div>

      {/* Frame Indicator (Progress Bar Style for 36 frames) */}
      <div style={{ display: 'flex', justifyContent: 'center', marginTop: '1rem' }}>
        <div style={{ width: '80%', height: '4px', background: 'var(--sz-gray-300)', borderRadius: '2px', position: 'relative' }}>
          <div style={{
            position: 'absolute',
            left: `${(currentFrame / (TOTAL_FRAMES - 1)) * 100}%`,
            top: '50%',
            transform: 'translate(-50%, -50%)',
            width: '16px',
            height: '16px',
            borderRadius: '50%',
            background: 'var(--sz-blue-700)',
            transition: 'left 0.1s linear'
          }} />
        </div>
      </div>

      <style>{`
        .hotspot-btn {
          display: flex;
          flex-direction: column;
          align-items: center;
          gap: 4px;
          background: transparent;
          border: none;
          cursor: pointer;
          transform: translate(-50%, -50%);
          transition: all 0.2s cubic-bezier(0.4, 0, 0.2, 1);
          z-index: 10;
        }

        .hotspot-icon {
          width: 32px;
          height: 32px;
          border-radius: 50%;
          background: rgba(0, 35, 90, 0.85);
          color: white;
          display: flex;
          align-items: center;
          justify-content: center;
          border: 2px solid rgba(255, 255, 255, 0.9);
          box-shadow: 0 4px 12px rgba(0,0,0,0.2), 0 0 0 0 rgba(0, 84, 166, 0.4);
          animation: pulse-blue 2s infinite;
          backdrop-filter: blur(4px);
        }

        .hotspot-label {
          background: rgba(255, 255, 255, 0.95);
          color: var(--sz-blue-900);
          padding: 4px 12px;
          border-radius: 12px;
          font-size: 0.75rem;
          font-weight: 700;
          box-shadow: 0 4px 12px rgba(0,0,0,0.15);
          opacity: 0;
          transform: translateY(10px);
          transition: all 0.2s ease-out;
          pointer-events: none;
          white-space: nowrap;
        }

        .hotspot-btn:hover {
          transform: translate(-50%, -50%) scale(1.15);
          z-index: 20;
        }

        .hotspot-btn:hover .hotspot-label {
          opacity: 1;
          transform: translateY(0);
        }

        .hotspot-btn.damaged .hotspot-icon {
          background: rgba(239, 68, 68, 0.9);
          animation: pulse-red 2s infinite;
          border-color: #fca5a5;
        }

        @keyframes pulse-blue {
          0% { box-shadow: 0 4px 12px rgba(0,0,0,0.2), 0 0 0 0 rgba(0, 84, 166, 0.4); }
          70% { box-shadow: 0 4px 12px rgba(0,0,0,0.2), 0 0 0 10px rgba(0, 84, 166, 0); }
          100% { box-shadow: 0 4px 12px rgba(0,0,0,0.2), 0 0 0 0 rgba(0, 84, 166, 0); }
        }

        @keyframes pulse-red {
          0% { box-shadow: 0 4px 12px rgba(0,0,0,0.2), 0 0 0 0 rgba(239, 68, 68, 0.4); }
          70% { box-shadow: 0 4px 12px rgba(0,0,0,0.2), 0 0 0 10px rgba(239, 68, 68, 0); }
          100% { box-shadow: 0 4px 12px rgba(0,0,0,0.2), 0 0 0 0 rgba(239, 68, 68, 0); }
        }
      `}</style>
    </div>
  );
}
