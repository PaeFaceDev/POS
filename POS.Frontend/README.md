# POS Frontend

Next.js frontend for the POS System with real-time updates using SignalR.

## Features

- Modern UI with TailwindCSS
- Real-time product and order updates via SignalR
- Shopping cart with Zustand state management
- Product search and filtering
- Order management
- Responsive design
- Dark mode support

## Installation

```bash
npm install
```

## Configuration

Create a `.env.local` file:

```env
NEXT_PUBLIC_API_URL=http://localhost:5000
```

## Running

```bash
npm run dev
```

## Build

```bash
npm run build
npm start
```

## Project Structure

- `src/app/` - Next.js app directory
- `src/components/` - React components
- `src/lib/` - Utilities and API client
- `src/store/` - Zustand state management
