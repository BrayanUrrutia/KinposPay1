# KinPOS Pay - Next.js Edition

A modern, secure payment gateway integration with KinPOS for processing 3DS (3D Secure) transactions.

## Features

- ✅ Modern Next.js 16 with TypeScript
- ✅ KinPOS API Integration
- ✅ 3DS Payment Processing
- ✅ Secure Authentication
- ✅ Responsive UI with Tailwind CSS
- ✅ Server-side Payment Processing
- ✅ Payment Response Handling
- ✅ Production-ready Architecture

## Prerequisites

- Node.js 18+ (LTS recommended)
- npm, yarn, pnpm, or bun
- KinPOS API credentials (URL, username, password)
- Merchant and Terminal IDs

## Getting Started

### 1. Installation

```bash
# Clone the repository
git clone <your-repo-url>
cd kinpos-pay

# Install dependencies
npm install
# or
yarn install
# or
pnpm install
```

### 2. Configuration

Create a `.env.local` file based on `.env.local.example`:

```bash
cp .env.local.example .env.local
```

Fill in your KinPOS credentials:

```env
NEXT_PUBLIC_APP_URL=https://your-domain.com
KINPOS_API_URL=https://your-kinpos-api.com
KINPOS_USERNAME=your_api_username
KINPOS_PASSWORD=your_api_password
KINPOS_MERCHANT_ID=your_merchant_id
KINPOS_TERMINAL_ID=your_terminal_id
ENCRYPTION_KEY=your_secret_key
```

### 3. Development

```bash
npm run dev
```

Open [http://localhost:3000](http://localhost:3000) to view the application.

## Project Structure

```
kinpos-pay/
├── app/
│   ├── api/
│   │   └── payment/
│   │       └── response/       # Payment response callback handler
│   ├── layout.tsx              # Root layout
│   ├── page.tsx                # Home page
│   └── globals.css             # Global styles
├── components/
│   ├── PaymentForm.tsx         # Main payment form
│   ├── Header.tsx              # Header component
│   ├── ErrorAlert.tsx          # Error notification
│   ├── SuccessAlert.tsx        # Success notification
│   └── LoadingSpinner.tsx      # Loading indicator
├── lib/
│   ├── paymentService.ts       # Payment processing logic
│   ├── paymentPayloadBuilder.ts # Request payload construction
│   └── security.ts             # Encryption and signing utilities
├── public/                      # Static assets
├── tailwind.config.js          # Tailwind CSS configuration
├── tsconfig.json               # TypeScript configuration
└── package.json                # Dependencies and scripts
```

## Usage

### Processing a Payment

1. Fill in the payment form with:
   - API credentials (URL, username, password)
   - Merchant and Terminal IDs
   - Purchase amount and currency
   - Payer information
   - Transaction references (optional)

2. Click "Process Payment"

3. The application will:
   - Authenticate with KinPOS API
   - Build and send the payment request
   - Handle 3DS challenges if required
   - Display success or error messages

### API Endpoints

#### POST `/api/payment/response`
Receives payment responses from KinPOS:
```json
{
  "Status": "00",
  "ResponseCode": "00",
  "PaymentData": {
    "Ref_2": "payment_reference"
  }
}
```

#### GET `/api/payment/response?reference=XXX&merchantId=XXX`
Check payment status:
```json
{
  "status": "success|failed|pending",
  "reference": "payment_reference"
}
```

## Security Considerations

- ✅ Environment variables for sensitive data
- ✅ SHA256 signature verification
- ✅ Secure HTTPS communication with KinPOS
- ✅ No card data storage (PCI-DSS compliant)
- ✅ Server-side payment processing
- ✅ CSRF protection
- ✅ Input validation and sanitization

## Deployment

### Deploy to Vercel

```bash
# Install Vercel CLI
npm i -g vercel

# Deploy
vercel
```

Or connect your GitHub repository directly to Vercel for automatic deployments.

### Environment Variables for Production

Add these to your Vercel project settings:
- `NEXT_PUBLIC_APP_URL`
- `KINPOS_API_URL`
- `KINPOS_USERNAME`
- `KINPOS_PASSWORD`
- `KINPOS_MERCHANT_ID`
- `KINPOS_TERMINAL_ID`
- `ENCRYPTION_KEY`

## Development

### Code Quality

```bash
# Run linter
npm run lint

# Build for production
npm run build
```

### Testing

Create test files in the same directory as components:
```
components/
├── PaymentForm.tsx
└── PaymentForm.test.tsx
```

## Migration from ASP.NET

This project is a complete rewrite of the original ASP.NET MVC application in modern Next.js. Key improvements:

| Aspect | ASP.NET MVC | Next.js |
|--------|------------|---------|
| Deployment | IIS Server | Vercel (Serverless) |
| Database | SQL Server | Flexible (any DB) |
| API | Web API Controllers | Next.js Route Handlers |
| UI Framework | ASP.NET MVC Views | React Components |
| Build | Visual Studio | npm/yarn/pnpm |
| Performance | Traditional Server | Serverless + Edge |

## Troubleshooting

### Authentication Fails
- Verify API URL is correct
- Check username and password
- Ensure API credentials have proper permissions

### Payment Processing Fails
- Verify merchant and terminal IDs
- Check amount format (last 2 digits are decimal)
- Ensure payer information is complete

### 3DS Challenges
- Verify `NEXT_PUBLIC_APP_URL` is set correctly
- Check that response URL is accessible from internet
- Ensure SSL certificate is valid

## Support

For issues or questions:
1. Check the troubleshooting section above
2. Review KinPOS API documentation
3. Check application logs in Vercel dashboard
4. Create an issue in the repository

## License

MIT License - See LICENSE file for details

## Changelog

### Version 2.0 (Current)
- Complete rewrite from ASP.NET MVC to Next.js
- Modern React with TypeScript
- Improved security and error handling
- Better user experience
- Serverless deployment ready

### Version 1.0
- Original ASP.NET MVC implementation

---

**Created with ❤️ by Your Team**
