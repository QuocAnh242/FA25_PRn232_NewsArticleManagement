# FPT News Frontend

React.js frontend application for FPT News Management System with clean architecture.

## Features

- Authentication (Login/Register)
- News Articles Management
- Categories Management
- Users Management (Admin)
- Responsive Design matching FPT Education style

## Tech Stack

- React 18
- React Router DOM
- Axios
- React Hook Form
- React Query
- Vite

## Getting Started

### Prerequisites
- Node.js 18+ installed
- Backend API running on `https://localhost:7260`

### Installation

1. Install dependencies:
```bash
npm install
```

2. Start development server:
```bash
npm run dev
```

The app will be available at `http://localhost:5173`

### Important Notes

**Before running the frontend, make sure:**
1. The backend API is running on `https://localhost:7260`
2. The database connection is configured correctly
3. CORS is enabled in the backend (already configured in Program.cs)

**If you see connection errors:**
- Check that the backend is running
- Verify the backend URL in `vite.config.js` matches your backend port
- Check browser console for detailed error messages

### Build for Production

```bash
npm run build
```

The built files will be in the `dist` folder.

## API Configuration

The frontend uses a proxy in development mode (configured in `vite.config.js`). 
For production, set the `VITE_API_BASE_URL` environment variable.

