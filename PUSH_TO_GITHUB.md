# Push to GitHub - Authentication Required

## 🔐 Authentication Methods

### Option 1: Personal Access Token (Recommended)

1. **Create a Personal Access Token:**
   - Go to: https://github.com/settings/tokens
   - Click "Generate new token" → "Generate new token (classic)"
   - Give it a name: "Course Feedback Project"
   - Select scopes: Check `repo` (full control of private repositories)
   - Click "Generate token"
   - **COPY THE TOKEN** (you won't see it again!)

2. **Push using the token:**
   ```bash
   cd /home/been/Documents/Course-Feedback-Management-System
   git push -u origin main
   ```
   - When prompted for username: enter `mubeenwaris`
   - When prompted for password: **paste your token** (not your GitHub password)

### Option 2: SSH (Alternative)

1. **Check if you have SSH keys:**
   ```bash
   ls -la ~/.ssh
   ```

2. **Generate SSH key (if needed):**
   ```bash
   ssh-keygen -t ed25519 -C "mubeenwaris2003@gmail.com"
   # Press Enter to accept default location
   # Press Enter for no passphrase (or set one)
   ```

3. **Add SSH key to GitHub:**
   ```bash
   cat ~/.ssh/id_ed25519.pub
   # Copy the output
   ```
   - Go to: https://github.com/settings/keys
   - Click "New SSH key"
   - Paste your key and save

4. **Change remote to SSH:**
   ```bash
   cd /home/been/Documents/Course-Feedback-Management-System
   git remote set-url origin git@github.com:mubeenwaris/Course-Feedback-Management-System.git
   git push -u origin main
   ```

### Option 3: GitHub CLI

```bash
# Install GitHub CLI (if not installed)
# Then authenticate:
gh auth login

# Then push:
cd /home/been/Documents/Course-Feedback-Management-System
git push -u origin main
```

## 📝 Quick Commands Summary

**After setting up authentication, run:**
```bash
cd /home/been/Documents/Course-Feedback-Management-System
git push -u origin main
```

## ⚠️ Important Notes

- Make sure the repository exists on GitHub first: https://github.com/new
- Repository name: `Course-Feedback-Management-System`
- Don't initialize with README (we already have one)

