# Deployment

Deployment is not decided.

Samir has not chosen a host or any other paid service. These docs do not name one, and they do not lock a vendor. Prefer low operational cost when that choice is made.

What exists today:

- Pull-request CI is GitHub Actions. It restores, checks formatting, builds, and tests the API, and it lints and builds the web app. It does not deploy.
- Local PostgreSQL runs in Docker Compose on a developer machine. That Compose file is not a production deployment.
- Hangfire is the planned job runner. It is not wired, and choosing it does not choose where the app runs.

When a host is chosen, update this guide in that pull request and add a line to [the architecture index](../architecture/README.md). Until then, leave this page as the record that deployment is open.
