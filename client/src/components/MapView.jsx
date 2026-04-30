import React from 'react';
import { MapContainer, TileLayer, Marker, Popup } from 'react-leaflet';
import L from 'leaflet';
import 'leaflet/dist/leaflet.css';
import './MapView.css'

//Location icon design
const createCustomIcon = (identityNumber) => {
    return L.divIcon({
        className: 'custom-student-marker',
        html: `
            <div class="student-marker-body">
                ${identityNumber}
                <div class="student-marker-triangle-outer"></div>
                <div class="student-marker-triangle-inner"></div>
            </div>
        `,
        iconSize: [90, 35],
        iconAnchor: [45, 35] 
    });
};

const MapView = ({ students = [] }) => {
  //center map
  const center = [31.7750, 35.2315]; 
  
  return (
    <MapContainer 
        center={center} 
        zoom={17} 
        minZoom={15} 
        style={{ height: "500px", width: "100%", borderRadius: "8px" }}
    >
      <TileLayer
          url="https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png"
          attribution='&copy; OpenStreetMap contributors'
      />

      {students.map(student => {
        if (!student.location || !student.location.latitude || !student.location.longitude) {
            return null;
        }

        const idNumber = student.identityNumber || student.IdentityNumber;

        return (
          <Marker 
            key={student.id || idNumber} 
            position={[student.location.latitude, student.location.longitude]} 
            icon={createCustomIcon(idNumber)}
          >
            <Popup>
              <div style={{ textAlign: 'right', direction: 'rtl' }}>
                ת.ז: {idNumber} <br />
                עודכן ב: {student.location.lastUpdate ? new Date(student.location.lastUpdate).toLocaleTimeString('he-IL') : 'לא ידוע'}
              </div>
            </Popup>
          </Marker>
        );
      })}
    </MapContainer>
  );
};

export default MapView;