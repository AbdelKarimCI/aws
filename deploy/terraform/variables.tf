variable "region" {
  description = "Région AWS cible."
  type        = string
  default     = "eu-west-1"
}

variable "project_name" {
  description = "Préfixe du projet."
  type        = string
  default     = "facturation"
}

variable "environment" {
  description = "Nom de l'environnement (dev, staging, prod, ...)."
  type        = string
  default     = "dev"
}

variable "github_organisation" {
  description = "Organisation ou utilisateur GitHub autorisé."
  type        = string
}

variable "github_repository" {
  description = "Nom du dépôt GitHub."
  type        = string
}

variable "github_ref_filter" {
  description = "Filtre de référence GitHub autorisé (refs/heads/main, refs/tags/v*...)."
  type        = string
  default     = "refs/heads/main"
}

variable "create_github_oidc_provider" {
  description = "Créer le provider OIDC GitHub si inexistant."
  type        = bool
  default     = false
}

variable "github_oidc_provider_arn" {
  description = "ARN d'un provider OIDC GitHub déjà existant (ignorer si create_github_oidc_provider=true)."
  type        = string
  default     = null
}

variable "dynamodb_read_capacity" {
  description = "Capacité de lecture provisionnée pour la table d'audit."
  type        = number
  default     = 1
}

variable "dynamodb_write_capacity" {
  description = "Capacité d'écriture provisionnée pour la table d'audit."
  type        = number
  default     = 1
}
