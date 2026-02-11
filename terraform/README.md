# Medicaid Eligibility API - Terraform Infrastructure

This directory contains Terraform infrastructure-as-code for deploying the Medicaid Eligibility API to AWS.

## Architecture Overview

The infrastructure includes:

- **VPC**: Virtual Private Cloud with public and private subnets across multiple availability zones
- **ECR**: Elastic Container Registry for Docker image storage
- **ECS Fargate**: Serverless container orchestration
- **Application Load Balancer**: HTTPS load balancing with health checks
- **Auto Scaling**: CPU and memory-based scaling policies
- **CloudWatch**: Logging, monitoring, and alerting
- **IAM**: Roles and policies for secure access

## Prerequisites

1. **AWS CLI** configured with appropriate credentials
2. **Terraform** >= 1.0.0
3. **Docker** for building and pushing container images
4. (Optional) **SSL Certificate** in ACM for HTTPS

## Quick Start

### 1. Initialize Terraform

```bash
cd terraform
terraform init
```

### 2. Configure Variables

Copy the example variables file and customize:

```bash
cp terraform.tfvars.example terraform.tfvars
```

Edit `terraform.tfvars` with your values:

```hcl
project_name = "medicaid-eligibility"
environment  = "dev"
aws_region   = "us-west-2"

# Add your SSL certificate ARN for HTTPS
certificate_arn = "arn:aws:acm:us-west-2:123456789012:certificate/..."

# Add your email for alarm notifications
alarm_email = "your-email@example.com"
```

### 3. Plan and Apply

```bash
# Review planned changes
terraform plan

# Apply infrastructure
terraform apply
```

### 4. Build and Push Docker Image

After Terraform creates the ECR repository:

```bash
# Get ECR repository URL from Terraform output
ECR_URL=$(terraform output -raw ecr_repository_url)

# Authenticate with ECR
aws ecr get-login-password --region us-west-2 | docker login --username AWS --password-stdin $ECR_URL

# Build the Docker image
cd ../dotnet
docker build -t medicaid-eligibility-api .

# Tag and push
docker tag medicaid-eligibility-api:latest $ECR_URL:latest
docker push $ECR_URL:latest
```

### 5. Verify Deployment

```bash
# Get ALB DNS name
terraform output alb_dns_name

# Test the health endpoint
curl http://<alb-dns-name>/health

# Test the API
curl http://<alb-dns-name>/api/eligibility/fpl?year=2024
```

## Module Structure

```
terraform/
├── main.tf                 # Main configuration
├── variables.tf            # Input variables
├── outputs.tf              # Output values
├── terraform.tfvars.example
└── modules/
    ├── vpc/                # VPC, subnets, NAT gateway
    ├── ecr/                # Container registry
    ├── ecs/                # Fargate cluster and service
    ├── alb/                # Application Load Balancer
    ├── iam/                # IAM roles and policies
    └── cloudwatch/         # Logging and monitoring
```

## Configuration Options

### VPC Configuration

| Variable | Description | Default |
|----------|-------------|---------|
| `vpc_cidr` | VPC CIDR block | `10.0.0.0/16` |
| `az_count` | Number of availability zones | `2` |
| `public_subnet_cidrs` | Public subnet CIDR blocks | `["10.0.1.0/24", "10.0.2.0/24"]` |
| `private_subnet_cidrs` | Private subnet CIDR blocks | `["10.0.10.0/24", "10.0.11.0/24"]` |

### ECS Configuration

| Variable | Description | Default |
|----------|-------------|---------|
| `ecs_cpu` | CPU units (256 = 0.25 vCPU) | `256` |
| `ecs_memory` | Memory in MB | `512` |
| `ecs_desired_count` | Initial task count | `2` |
| `ecs_min_capacity` | Minimum tasks for auto-scaling | `1` |
| `ecs_max_capacity` | Maximum tasks for auto-scaling | `4` |

### Auto Scaling

| Variable | Description | Default |
|----------|-------------|---------|
| `ecs_cpu_target_value` | Target CPU % for scaling | `70` |
| `ecs_memory_target_value` | Target memory % for scaling | `80` |

## Outputs

After applying, Terraform provides these outputs:

- `ecr_repository_url` - ECR repository URL for pushing images
- `alb_dns_name` - ALB DNS name for accessing the API
- `api_endpoint` - Full API endpoint URL
- `ecs_cluster_name` - ECS cluster name
- `log_group_name` - CloudWatch log group name

## Remote State Configuration

For team collaboration, configure remote state backend in `main.tf`:

```hcl
terraform {
  backend "s3" {
    bucket         = "your-terraform-state-bucket"
    key            = "medicaid-eligibility/terraform.tfstate"
    region         = "us-west-2"
    encrypt        = true
    dynamodb_table = "terraform-lock"
  }
}
```

## CI/CD Integration

Example GitHub Actions workflow:

```yaml
name: Deploy

on:
  push:
    branches: [main]

jobs:
  deploy:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v4
      
      - name: Configure AWS credentials
        uses: aws-actions/configure-aws-credentials@v4
        with:
          aws-access-key-id: ${{ secrets.AWS_ACCESS_KEY_ID }}
          aws-secret-access-key: ${{ secrets.AWS_SECRET_ACCESS_KEY }}
          aws-region: us-west-2

      - name: Login to ECR
        id: ecr-login
        uses: aws-actions/amazon-ecr-login@v2

      - name: Build and push Docker image
        run: |
          cd dotnet
          docker build -t ${{ steps.ecr-login.outputs.registry }}/medicaid-eligibility-api:${{ github.sha }} .
          docker push ${{ steps.ecr-login.outputs.registry }}/medicaid-eligibility-api:${{ github.sha }}

      - name: Update ECS service
        run: |
          aws ecs update-service \
            --cluster medicaid-eligibility-dev-cluster \
            --service medicaid-eligibility-dev-service \
            --force-new-deployment
```

## Security Considerations

1. **Network Security**: ECS tasks run in private subnets with no public IP
2. **ALB Security**: Security groups restrict ingress to HTTP/HTTPS only
3. **IAM**: Least-privilege policies for ECS task execution
4. **Encryption**: S3 bucket encryption, ECR image encryption
5. **Logging**: VPC flow logs, ALB access logs, application logs

## Cost Optimization

For non-production environments:

1. Use Fargate Spot capacity provider
2. Reduce `ecs_desired_count` to 1
3. Reduce `log_retention_days`
4. Use smaller CPU/memory allocations

## Cleanup

To destroy all resources:

```bash
terraform destroy
```

**Note**: This will delete all infrastructure including data. Ensure you have backups before destroying production environments.

## Troubleshooting

### Tasks failing to start

1. Check CloudWatch logs: `/ecs/medicaid-eligibility-dev`
2. Verify ECR image exists and is accessible
3. Check security group rules

### Health checks failing

1. Verify application starts on port 8080
2. Check `/health` endpoint returns 200
3. Review ALB target group health

### Auto scaling not working

1. Verify CloudWatch metrics are being collected
2. Check auto-scaling policies in AWS console
3. Review scaling activity in ECS service events
