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