# Angular2026

A modern Angular 16 application with Material Design 3, SCSS styling, client-side routing, and Karma/Jasmine testing configured.

## Features

✅ **SCSS Styling** - Advanced CSS with variables, mixins, and responsive breakpoints  
✅ **Material Design 3** - Expressive Material Web Theme with modern color palette  
✅ **Angular Router** - Client-side routing with navigation between Home and About pages  
✅ **Responsive UI** - Mobile-first design using Flexbox and CSS Grid  
✅ **Karma & Jasmine** - Pre-configured testing environment with unit tests  
✅ **TypeScript 5** - Strict type checking and modern language features  

## Project Structure

```
Angular2026/
├── src/
│   ├── app/
│   │   ├── pages/
│   │   │   ├── home/          # Home page component
│   │   │   └── about/         # About page component
│   │   ├── app.component.ts   # Root component
│   │   ├── app.module.ts      # App module
│   │   └── app-routing.module.ts  # Routing configuration
│   ├── styles.scss            # Global Material Design 3 styles
│   ├── index.html
│   └── main.ts
├── angular.json               # Angular CLI configuration
├── karma.conf.js             # Testing configuration
├── tsconfig.json             # TypeScript configuration
└── package.json
```

## Getting Started

### Prerequisites

- Node.js (v16+)
- npm (v7+)

### Installation

```bash
# Navigate to the project directory
cd Angular2026

# Install dependencies
npm install
```

### Development Server

```bash
# Start development server with live reload
npm start
```

The application will open in your default browser at `http://localhost:4200`

### Build

```bash
# Build for production
npm build
```

The build artifacts will be stored in the `dist/` directory.

### Testing

```bash
# Run Karma & Jasmine tests
npm test

# Run tests in watch mode
npm run test:watch
```

## Material Design 3 Theme

The application uses Material Design 3 (Material Web) with an expressive color palette:

- **Primary Color**: #6750a4 (Purple)
- **Surface Color**: #fffbfe (Off-white)
- **Error Color**: #b3261e (Red)

Customize colors in `src/styles.scss` by updating the CSS variables in the `:root` selector.

## Responsive Design

The UI is fully responsive with breakpoints at:
- **Mobile**: < 768px
- **Tablet**: 768px - 1024px
- **Desktop**: > 1024px

## Scripts

| Command | Description |
|---------|-------------|
| `npm start` | Start development server |
| `npm build` | Build for production |
| `npm test` | Run Karma & Jasmine tests |
| `npm run test:watch` | Run tests in watch mode |
| `npm run lint` | Lint TypeScript files |

## Technologies

- **Angular**: 16.x
- **TypeScript**: 5.x
- **Sass**: 1.60+
- **Karma**: 6.4+ (testing framework)
- **Jasmine**: 4.5+ (assertion library)
- **Material Web**: 1.0+ (design system)

## License

This project is open source and available under the MIT License.
