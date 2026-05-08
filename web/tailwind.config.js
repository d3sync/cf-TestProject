/** @type {import('tailwindcss').Config} */
module.exports = {
  content: ['./src/**/*.{html,ts}'],
  theme: {
    extend: {
      colors: {
        // Brite-inspired palette: electric lime + hot pink on near-black.
        ink: {
          900: '#0b0d12',
          800: '#11141b',
          700: '#181c25',
          600: '#222633',
          500: '#2c3142',
        },
        lime: {
          DEFAULT: '#c5f900',
          400: '#d6ff3d',
          500: '#c5f900',
          600: '#a8d600',
        },
        flamingo: {
          DEFAULT: '#ff3b8b',
          400: '#ff66a3',
          500: '#ff3b8b',
          600: '#e02473',
        },
      },
      fontFamily: {
        sans: ['"Inter"', 'system-ui', 'sans-serif'],
      },
      boxShadow: {
        glow: '0 10px 30px -10px rgba(197,249,0,0.45)',
        pop: '0 8px 24px -6px rgba(255,59,139,0.45)',
      },
    },
  },
  plugins: [],
};
