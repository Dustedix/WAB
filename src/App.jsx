import React, { useState } from 'react';
import Header from './components/Header';
import InspectionSummary from './components/InspectionSummary';
import VehicleInspector from './components/VehicleInspector';
import DamageLoggerModal from './components/DamageLoggerModal';

export default function App() {
  const [damages, setDamages] = useState([]);
  const [isModalOpen, setIsModalOpen] = useState(false);
  const [selectedContext, setSelectedContext] = useState(null);
  const [focusFrame, setFocusFrame] = useState(null);

  const handlePartClick = (context) => {
    // If it's a string from older components, wrap it in an object
    const ctx = typeof context === 'string' ? { part: context } : context;
    setSelectedContext(ctx);
    setIsModalOpen(true);
  };

  const handleSaveDamage = (damageRecord) => {
    const newDamage = {
      ...selectedContext,
      ...damageRecord,
      id: Date.now().toString()
    };
    setDamages([...damages, newDamage]);
    setIsModalOpen(false);
  };

  const handleRemoveDamage = (id) => {
    setDamages(damages.filter(d => d.id !== id));
  };

  const handleDamageClick = (damage) => {
    if (damage.frame !== undefined) {
      setFocusFrame({ frame: damage.frame, ts: Date.now() });
    }
  };

  return (
    <div className="app-container">
      <Header />
      
      <main className="app-main">
        <div className="content-area" style={{ 
          display: 'flex', 
          flexDirection: 'column',
          background: 'radial-gradient(circle at center, #f8fafc 0%, #e2e8f0 100%)'
        }}>
          <VehicleInspector 
            onPartClick={handlePartClick} 
            damages={damages} 
            focusFrame={focusFrame}
          />
        </div>
        
        <InspectionSummary 
          damages={damages} 
          onRemoveDamage={handleRemoveDamage}
          onDamageClick={handleDamageClick}
        />
      </main>

      <DamageLoggerModal 
        isOpen={isModalOpen}
        onClose={() => setIsModalOpen(false)}
        onSave={handleSaveDamage}
        context={selectedContext}
      />
    </div>
  );
}
