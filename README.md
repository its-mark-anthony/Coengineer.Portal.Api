# Coengineer.Portal.Api
Coengineer Portal API repository

# Run the API
1. Need to Update the Launch Settings for each individual microservice
2. Then update Visual Studio settings to load multiple projects
3. Run Postman and see if it is working

# Add / Delete Microservice
1. Update Jenkinsfile to remove or add the microservice
2. Go to Coengineer Charts and remove or add the microservices in the portal-api config
3. Push changes to Helm Charts
4. Go to Staging Jenkins to make a build on Coengineer Charts
5. Push all changes to Portal API
6. Make a build

# Deployment Workflow
- Make sure all the target source code are in `develop` branch
- Once everything is settled.

- Deploy changes to `development` environment
  - Create the target version for the release
  - Go to target repo <https://github.com/Coengineeer-Pty-Ltd/Coengineer.Portal.Api
    - Click `View all branches` or follow this link <https://github.com/Coengineeer-Pty-Ltd/Coengineer.Portal.Api/branches
    - Click `New branch` button
    - `Source: develop`
      - Create name `release-0.*.*` depending on target branch
      - After creation of the release branch
      - Delete the `main` branch and recreate using `release-0.*.*`
      - Check the action and see if the build to development branch is started.

- Deploy changes to `production` environment
  - Make sure the release version branch is created from development environment
  - Go to target repo <https://github.com/Coengineeer-Pty-Ltd/Coengineer.Portal.Api
    - Click `View all branches` or follow this link <https://github.com/Coengineeer-Pty-Ltd/Coengineer.Portal.Api/branches
    - Click `New branch` button
    - `Source: release-0.*.*`
      - Delete the `release` branch and recreate using the selected source
      - Check the action and see if the build to production branch is started.
    - Delete the excess max of 10 release version branch.
