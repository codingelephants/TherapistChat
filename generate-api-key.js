// Generate a secure API key for the backend
// Run this script to generate a new API key

const crypto = require('crypto');

// Generate a secure random API key
const apiKey = crypto.randomBytes(32).toString('hex');

console.log('Generated API Key:');
console.log(apiKey);
console.log('\nAdd this to your backend/appsettings.json:');
console.log(`"ApiKeyValue": "${apiKey}"`);
console.log('\nAnd to your frontend .env file:');
console.log(`VITE_BACKEND_API_KEY=${apiKey}`);
