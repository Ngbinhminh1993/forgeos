# Infrastructure as code (Terraform, Phase 4)
- bootstrap/ : S3 state bucket + lock, budget alerts (create first)
- modules/ : network, rds, ecs-service, iot-core, cognito, static-site
- envs/dev/ : the only environment at first; tagged project=forgeos, env=dev
Nothing is created by clicking in the AWS console. Always plan teardown.
