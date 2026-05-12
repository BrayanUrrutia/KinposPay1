# KinPOS Pay - Deployment Guide

## Quick Deploy to Vercel

### Option 1: CLI (Recommended)

```bash
# Install Vercel CLI globally (if not already installed)
npm install -g vercel

# Deploy from project directory
cd /path/to/kinpos-pay
vercel
```

Follow the prompts to:
1. Link to your Vercel account or create one
2. Select the project scope
3. Confirm project settings
4. Add environment variables when prompted

### Option 2: GitHub Integration

1. Push this project to GitHub:
```bash
git remote add origin <your-github-repo>
git push -u origin master
```

2. Go to [Vercel Dashboard](https://vercel.com/dashboard)
3. Click "Add New..." → "Project"
4. Select your GitHub repository
5. Configure environment variables
6. Click "Deploy"

### Option 3: Git Connected (Current)

Since this project is already connected to GitHub:

1. Ensure all changes are committed:
```bash
git status
git add .
git commit -m "Transform ASP.NET to Next.js"
git push
```

2. Go to your Vercel project settings
3. Check that it's linked to your GitHub repository
4. Any push to the repository will trigger automatic deployment

## Environment Setup

### 1. Create `.env.local` Locally

For local development:
```bash
cp .env.local.example .env.local
```

Fill in your actual values:
```env
NEXT_PUBLIC_APP_URL=http://localhost:3000

KINPOS_API_URL=https://your-kinpos-api.com
KINPOS_USERNAME=your_username
KINPOS_PASSWORD=your_password
KINPOS_MERCHANT_ID=your_merchant_id
KINPOS_TERMINAL_ID=your_terminal_id

ENCRYPTION_KEY=your_secret_key_32_chars_minimum
```

### 2. Add Environment Variables to Vercel

After deploying to Vercel:

```bash
vercel env add NEXT_PUBLIC_APP_URL
vercel env add KINPOS_API_URL
vercel env add KINPOS_USERNAME
vercel env add KINPOS_PASSWORD
vercel env add KINPOS_MERCHANT_ID
vercel env add KINPOS_TERMINAL_ID
vercel env add ENCRYPTION_KEY
```

Or via [Vercel Dashboard](https://vercel.com/dashboard):
1. Select your project
2. Go to "Settings" → "Environment Variables"
3. Add each variable

## Deployment Checklist

- [ ] All code is committed and pushed
- [ ] Environment variables are set in Vercel
- [ ] Vercel project is connected to GitHub repository
- [ ] Custom domain is configured (optional)
- [ ] SSL certificate is active
- [ ] KinPOS API is accessible from Vercel IPs
- [ ] Callback URL (`NEXT_PUBLIC_APP_URL/api/payment/response`) is whitelisted in KinPOS

## Post-Deployment

### 1. Verify Deployment

```bash
# Get deployment URL
vercel --prod

# Or check in Vercel Dashboard
```

### 2. Test Payment Flow

1. Open deployed URL
2. Fill in test credentials
3. Submit payment form
4. Verify response handling

### 3. Enable Auto-Deploy

- Push to `master` branch → Deploy to production
- Create PR or push to other branches → Deploy preview

### 4. Custom Domain (Optional)

```bash
vercel domains add your-custom-domain.com
```

Or via Vercel Dashboard:
1. Settings → Domains
2. Add your custom domain
3. Follow DNS instructions

## Troubleshooting

### Build Fails
```bash
# Clear cache and rebuild
vercel --prod --force
```

### Environment Variables Not Working
1. Verify variables are set in Vercel Dashboard
2. Check variable names match code exactly
3. Redeploy after adding variables

### API Connection Issues
1. Verify `KINPOS_API_URL` is correct
2. Ensure KinPOS whitelist includes Vercel IP ranges
3. Check network connectivity from Vercel to KinPOS

### Performance Issues
1. Check Vercel analytics in dashboard
2. Review function execution time
3. Optimize API calls

## Monitoring

### Logs

```bash
vercel logs [project-name] --follow
```

Or via [Vercel Dashboard](https://vercel.com/dashboard):
1. Select project
2. Go to "Deployments" → Select deployment
3. View build and runtime logs

### Analytics

In Vercel Dashboard:
1. Select project
2. Go to "Analytics"
3. Monitor performance metrics

## Scaling

Vercel automatically scales your deployment based on traffic. No configuration needed!

For high-traffic scenarios:
- Vercel auto-scales serverless functions
- Edge caching is enabled by default
- ISR (Incremental Static Regeneration) available

## Security Best Practices

- ✅ Keep environment variables secret
- ✅ Use HTTPS only (enabled by default)
- ✅ Enable Preview Protection (optional)
- ✅ Set up branch protection rules on GitHub
- ✅ Regularly update dependencies
- ✅ Monitor security alerts

## Rollback

To rollback to previous version:

```bash
vercel rollback [project-name]
```

Or via Vercel Dashboard:
1. Select project
2. Go to "Deployments"
3. Find previous deployment
4. Click "Promote to Production"

## Support

- Vercel Documentation: https://vercel.com/docs
- KinPOS API Docs: https://your-kinpos-docs.com
- GitHub Issues: Create an issue in your repository

---

**Happy Deploying! 🚀**
