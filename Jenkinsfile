// Validate the required environment variables
if (!env.DOCKER_HUB_REGISTRY ||
    !env.DOCKER_HUB_CREDENTIALS_ID ||
    !env.DATABASE_HOST ||
    !env.REDIS_CREDENTIALS_ID ||
    !env.GROWTHBOOK_URL_ID ||
    !params.TARGET_BRANCH) {
  error("You must provide all build parameters to run this job.")
}

// Environment Variables
def docker_hub_registry = env.DOCKER_HUB_REGISTRY;
def docker_hub_credentials_id = env.DOCKER_HUB_CREDENTIALS_ID;
def database_credentials_id = env.DATABASE_CREDENTIALS_ID;
def database_host = env.DATABASE_HOST;
def public_token_credentials_id = env.PUBLIC_TOKEN_CREDENTIALS_ID;
def private_token_credentials_id = env.PRIVATE_TOKEN_CREDENTIALS_ID;
def git_credentials_id = env.GIT_CREDENTIALS_ID;
def storage_credentials_id = env.STORAGE_CREDENTIALS_ID;
def storage_endpoint_suffix = env.STORAGE_ENDPOINT_SUFFIX;
def storage_cdn_host = env.STORAGE_CDN_HOST;
def rabbitmq_credentials_id = env.RABBITMQ_CREDENTIALS_ID;
def rabbitmq_webstomp_salt_id = env.RABBITMQ_WEBSTOMP_SALT_ID;
def rabbitmq_webstomp_host = env.RABBITMQ_WEBSTOMP_HOST;
def rabbitmq_webstomp_topic = env.RABBITMQ_WEBSTOMP_TOPIC;
def rabbitmq_webstomp_route_prefix = env.RABBITMQ_WEBSTOMP_ROUTE_PREFIX;
def hash_id_salt_id = env.HASH_ID_SALT_ID;
def redis_credentials_id = env.REDIS_CREDENTIALS_ID;
def growthbook_url_id = env.GROWTHBOOK_URL_ID;

// Parameters
def target_branch = params.TARGET_BRANCH;
def target_version = params.TARGET_VERSION;
def helm_chart_namespace = params.HELM_CHART_NAMESPACE;
def helm_chart_version = params.HELM_CHART_VERSION;
def helm_chart_local_path = params.HELM_CHART_LOCAL_PATH;
def enable_debugging = params.DEBUG_MODE;

// Assign local variables
def git_repository = "github.com/Coengineeer-Pty-Ltd/Coengineer.Portal.Api.git";
def build_slave_image_name = "coengineer/jnlp-slave-api";
def jenkins_slave_image_name = "${docker_hub_registry}/${build_slave_image_name}:latest"; // NB: Image must be built manually before first jenkins run
def build_target = "";
def helm_chart_name = "portal-api";
def image_namespace = "coengineer";
def image_version = "";
def version_prefix = "api";
def version_max = 10;
def pod_template_label = "jenkins-slave-api";
def docker_already_logged_in = false;

// Microservices Definitions with Path
def getImageDefinitions() {
    return [
        "portal-administration-api: coengineer.services/Coengineer.Portal.Administration.Api",
        "portal-engineeringdb-api: coengineer.services/Coengineer.Portal.EngineeringDb.Api",
        "portal-api: coengineer.gateway/Coengineer.Portal.Api"
    ];
}
def image_definitions = getImageDefinitions()

echo "Building with the following configuration:"
echo "Using JNLP slave container:"
echo "\t${jenkins_slave_image_name}"

// Create a Kubernetes Pod Template and run the job steps within the pod
podTemplate(
    label: pod_template_label,
    serviceAccount: 'default',
    slaveConnectTimeout: 600,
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
                        credentialsId: database_credentials_id,
                        usernameVariable: 'DB_USERNAME',
                        passwordVariable: 'DB_PASSWORD'
                    ),
                    usernamePassword(
                        credentialsId: rabbitmq_credentials_id,
                        usernameVariable: 'RABBITMQ_USERNAME',
                        passwordVariable: 'RABBITMQ_PASSWORD'
                    ),
                    usernamePassword(
                        credentialsId: storage_credentials_id,
                        usernameVariable: 'STORAGE_USERNAME',
                        passwordVariable: 'STORAGE_PASSWORD'
                    ),
                    usernamePassword(
                        credentialsId: redis_credentials_id,
                        usernameVariable: 'REDIS_USERNAME',
                        passwordVariable: 'REDIS_PASSWORD'
                    ),
                    string(
                        credentialsId: public_token_credentials_id,
                        variable: 'PUBLIC_TOKEN'
                    ),
                    string(
                        credentialsId: private_token_credentials_id,
                        variable: 'PRIVATE_TOKEN'
                    ),
                    string(
                        credentialsId: rabbitmq_webstomp_salt_id,
                        variable: 'RABBITMQ_WEBSTOMP_SALT'
                    ),
                    string(
                        credentialsId: hash_id_salt_id,
                        variable: 'HASH_ID_SALT'
                    ),
                    string(
                        credentialsId: growthbook_url_id,
                        variable: 'GROWTHBOOK_URL'
                    )
                ]) {
                    def decoded_growthbookurl = sh(returnStdout: true, script: 'echo ${GROWTHBOOK_URL} | base64 --decode').trim()

                    withEnv(["HELM_EXPERIMENTAL_OCI=1"]) {
                        sh("helm registry login ${docker_hub_registry} --username '$USERNAME' --password '$PASSWORD'")
                        sh("helm chart pull ${docker_hub_registry}/${helm_chart_namespace}/${helm_chart_name}:${helm_chart_version}")
                        sh("helm chart export ${docker_hub_registry}/${helm_chart_namespace}/${helm_chart_name}:${helm_chart_version} --destination ./${helm_chart_local_path}")
                        sh("helm upgrade ${helm_chart_name} ./${helm_chart_local_path}/${helm_chart_name} --install --force --wait \
                            --set replicaCount=1 \
                            --set image.tag=${image_version} \
                            --set configmap.dbHost='${database_host}' \
                            --set configmap.rabbitMqWebstompHost='${rabbitmq_webstomp_host}' \
                            --set configmap.rabbitMqWebstompTopic='${rabbitmq_webstomp_topic}' \
                            --set configmap.rabbitMqWebstompRoutePrefix='${rabbitmq_webstomp_route_prefix}' \
                            --set configmap.storageEndpointSuffix='${storage_endpoint_suffix}' \
                            --set configmap.storageCdnHost='${storage_cdn_host}' \
                            --set secret.rabbitMqUser='$RABBITMQ_USERNAME' \
                            --set secret.rabbitMqPassword='$RABBITMQ_PASSWORD' \
                            --set secret.rabbitMqWebstompSalt='$RABBITMQ_WEBSTOMP_SALT' \
                            --set secret.storageAccountName='$STORAGE_USERNAME' \
                            --set secret.storageAccountKey='$STORAGE_PASSWORD' \
                            --set secret.dbUser='$DB_USERNAME' \
                            --set secret.dbPassword='$DB_PASSWORD' \
                            --set secret.jwtPublicKey='$PUBLIC_TOKEN' \
                            --set secret.jwtPrivateKey='$PRIVATE_TOKEN' \
                            --set secret.hashIdSalt='$HASH_ID_SALT' \
                            --set secret.redisUser='$REDIS_USERNAME' \
                            --set secret.redisPassword='$REDIS_PASSWORD' \
                            --set secret.growthbookUrl='$decoded_growthbookurl'")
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
