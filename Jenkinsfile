// Validate the required environment variables
if (!env.DOCKER_HUB_REGISTRY ||
    !env.DOCKER_HUB_CREDENTIALS_ID ||
    !env.AZURE_KEYVAULT_ID ||
    !env.AZURE_APP_CLIENT_ID ||
    !env.HELM_CHART_NAMESPACE ||
    !env.HELM_CHART_VERSION ||
    !params.TARGET_BRANCH ||
    !params.TARGET_HOST ||
    !params.AUTH_HOST) {
  error("You must provide all build parameters to run this job.")
}

// Environment Variables
def docker_hub_registry = env.DOCKER_HUB_REGISTRY;
def docker_hub_credentials_id = env.DOCKER_HUB_CREDENTIALS_ID;
def azure_key_vault_id = env.AZURE_KEYVAULT_ID;
def azure_app_client_id = env.AZURE_APP_CLIENT_ID;
def git_credentials_id = env.GIT_CREDENTIALS_ID;
def helm_chart_namespace = env.HELM_CHART_NAMESPACE;
def helm_chart_version = env.HELM_CHART_VERSION;

// Parameters
def target_branch = params.TARGET_BRANCH;
def target_version = params.TARGET_VERSION;
def target_host = params.TARGET_HOST;
def auth_host = params.AUTH_HOST;
def enable_debugging = params.DEBUG_MODE;
def force_delete_instance = params.FORCE_DELETE_INSTANCE;

// Assign local variables
def git_repository = "github.com/Coengineeer-Pty-Ltd/Coengineer.Portal.Api.git";
def build_slave_image_name = "coengineer/jnlp-slave-api";
def jenkins_slave_image_name = "${docker_hub_registry}/${build_slave_image_name}:latest"; // NB: Image must be built manually before first jenkins run
def build_target = "";
def helm_chart_name = "portal-api";
def helm_chart_path = "./chart";
def image_namespace = "coengineer";
def image_version = "";
def version_prefix = "api";
def version_max = 10;
def pod_template_label = "jenkins-slave-runner";
def docker_already_logged_in = false;

// Microservices Definitions with Path
def getImageDefinitions() {
    return [
        "portal-administration-api: coengineer.services/Coengineer.Portal.Administration.Api",
        "portal-auth-api: coengineer.services/Coengineer.Portal.Idp.Api",
        "portal-api: coengineer.gateway/Coengineer.Portal.Api"
    ];
}
def image_definitions = getImageDefinitions()

echo "Building with the following configuration:"
echo "Using JNLP slave container:"
echo "\t${jenkins_slave_image_name}"

// Create a Kubernetes Pod Template and run the job steps within the pod
// See configuration: https://github.com/jenkinsci/kubernetes-plugin
podTemplate(
    label: pod_template_label,
    serviceAccount: 'default',
    slaveConnectTimeout: 600,
    activeDeadlineSeconds: 600,    // 10 minutes for the pod to be alive
    containers: [
        containerTemplate(
            name: 'jnlp',
            image: jenkins_slave_image_name,
            args: '${computer.jnlpmac} ${computer.name}',
            ttyEnabled: true,
            resourceRequestMemory: '200Mi',
            resourceLimitMemory: '2.0Gi',
            alwaysPullImage: true
        )
    ],
    volumes: [
        secretVolume(
            secretName: 'kaniko-secret',
            mountPath: '/kaniko/secret',
        )
    ]
){

    node (pod_template_label) {
        try {
            // Retrieve git properties for use in notifications
            stage('Checkout code') {
                checkout([
                    $class: 'GitSCM',
                    branches: [[name: "${target_branch}"]],
                    doGenerateSubmoduleConfigurations: false,
                    extensions: [],
                    submoduleCfg: [],
                    userRemoteConfigs: [
                        [
                            credentialsId: git_credentials_id,
                            url: "https://${git_repository}"
                        ]
                    ]
                ])

                commitSHA = sh(
                        returnStdout: true,
                        script: 'git rev-parse HEAD'
                    ).trim()
                commitSHAShort = commitSHA.take(6)
                commitMsg = sh(
                        returnStdout: true,
                        script: "git --no-pager show HEAD --pretty=%B -q"
                    ).trim()
                commitAuthor = sh(
                        returnStdout: true,
                        script: "git --no-pager show -s --format='%an <%ae>' HEAD"
                    ).trim()

                build_target = target_branch.replaceAll( 'origin/', '' )
                image_version = !target_version ?
                    build_target + "-" + commitSHAShort + "-" + System.currentTimeMillis() :
                    target_version.contains(version_prefix) ? target_version : "${version_prefix}-${target_version}";
            }

            // Turn off current instance on staging to save memory during build
            if (force_delete_instance) {
              try {
                stage('Turning off portal-api instances') {
                    echo "Turning off portal-api instance reference."

                    withCredentials([
                        usernamePassword(
                            credentialsId: docker_hub_credentials_id,
                            usernameVariable: 'USERNAME',
                            passwordVariable: 'PASSWORD'
                        )
                    ]) {

                        withEnv(["HELM_EXPERIMENTAL_OCI=1"]) {
                            sh("helm registry login ${docker_hub_registry} --username '$USERNAME' --password '$PASSWORD'")
                            sh("helm delete portal-api")
                        }
                    }
                }
              }
              catch (e) {
                echo "portal-api instance not found for deletion. skipping..."
              }
            }

            // Build and run unit test
            stage("Building packages and running unit test.") {
                for (image_definition in image_definitions) {
                    image_def_array = image_definition.split(": ")
                    image_name = image_def_array[0]
                    image_path = image_def_array[1]

                    echo "Building packages and running unit test for ${image_namespace}/${image_name}."
                    sh("dotnet restore ${image_path}")
                    sh("dotnet publish ${image_path} -c Release -o ${image_path}/out")
                }
            }

            // Create the docker image and tag for the latest environment
            stage("Creating and publishing images.") {
                for (image_definition in image_definitions) {
                    image_def_array = image_definition.split(": ")
                    image_name = image_def_array[0]
                    image_path = image_def_array[1]

                    echo "Creating docker image for ${image_namespace}/${image_name}."

                    withCredentials([
                        usernamePassword(
                            credentialsId: docker_hub_credentials_id,
                            usernameVariable: 'USERNAME',
                            passwordVariable: 'PASSWORD'
                        )
                    ]) {
                        if (!docker_already_logged_in) {
                            sh("cp /kaniko/secret/.dockerconfigjson /kaniko/.docker/config.json")
                            docker_already_logged_in = true;
                        }

                        withEnv(["DOCKER_CONFIG=/kaniko/.docker"]) {
                            sh("/kaniko/executor \
                                --context=dir://`pwd`/${image_path} \
                                --destination=${docker_hub_registry}/${image_namespace}/${image_name}:${image_version} \
                                --destination=${docker_hub_registry}/${image_namespace}/${image_name}:latest \
                                --force")
                        }
                    }
                }
            }

            // Run unit test and build all the packages to it
            stage("Deploying microservices to k8s.") {
                echo "Running unit and building packages for ${image_namespace}/${image_name}."

                withCredentials([
                    usernamePassword(
                        credentialsId: docker_hub_credentials_id,
                        usernameVariable: 'USERNAME',
                        passwordVariable: 'PASSWORD'
                    ),
                    usernamePassword(
                        credentialsId: azure_key_vault_id,
                        usernameVariable: 'AZURE_KEYVAULT_URL',
                        passwordVariable: 'AZURE_KEYVAULT_TENANT'
                    ),
                    usernamePassword(
                        credentialsId: azure_app_client_id,
                        usernameVariable: 'AZURE_APP_CLIENT',
                        passwordVariable: 'AZURE_APP_SECRET'
                    )
                ]) {

                    withEnv(["HELM_EXPERIMENTAL_OCI=1"]) {
                        sh("helm registry login ${docker_hub_registry} --username '$USERNAME' --password '$PASSWORD'")
                        sh("helm lint ${helm_chart_path}")

                        // Lets only push the changes to staging once we are not tagging.
                        if (!target_version) {
                          sh("helm upgrade ${helm_chart_name} ${helm_chart_path} --install --force --wait \
                              --set replicaCount=1 \
                              --set image.tag=${image_version} \
                              --set ingress.host='${target_host}' \
                              --set auth.ingress.host='${auth_host}' \
                              --set configmap.azureKeyVaultUrl='$AZURE_KEYVAULT_URL' \
                              --set configmap.azureTenantId='$AZURE_KEYVAULT_TENANT' \
                              --set configmap.azureClientId='$AZURE_APP_CLIENT' \
                              --set configmap.azureClientSecret='$AZURE_APP_SECRET'")
                        }
                    }
                }
            }

            // Tag all changes
            if (target_version) {
                stage('Tag version to git') {
                    echo "Deploying tag ${target_version} to Git Repository."

                    withCredentials([
                        usernamePassword(
                            credentialsId: git_credentials_id,
                            usernameVariable: 'USERNAME',
                            passwordVariable: 'PASSWORD'
                        )
                    ]) {
                        sh("git tag ${image_version}")
                        sh("git push https://${USERNAME}:${PASSWORD}@${git_repository} -f ${image_version}")

                        // Remove old tags and retain top version_max records
                        def old_tags = sh(
                          returnStdout: true,
                          script: "git tag --list --sort=version:refname '${version_prefix}*'"
                        )
                        if (old_tags) {
                            def old_tags_list = old_tags.split('\n');

                            for (int tag_index = 0; tag_index < (old_tags_list.size() - version_max); tag_index++) {
                              def git_tag = old_tags_list[tag_index];
                              echo "deleting tag ${git_tag}."
                              sh("git push --delete https://${USERNAME}:${PASSWORD}@${git_repository} -f ${git_tag}")
                            }
                        }
                    }
                }
            }
        }
        catch (e) {
            echo "Unexpected error occured deploying ${image_namespace}/${image_name}."
            currentBuild.result = "BUILD FAILED"

            if (enable_debugging) {
                stage('Debug failed build') {
                    echo "Sleeping 10 minutes. Try kubectl exec -it <pod-name> /bin/bash to figure out what went wrong."
                    sh "sleep 600"
                }
            }
        }
    }
}
