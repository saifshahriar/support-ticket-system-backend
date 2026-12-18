# Build and formatting tasks for the api.
#
#   make format   - format every source file
#   make check    - verify formatting without writing
#   make build    - build the solution
#   make test     - run the tests
#   make run      - start the api
#
.DEFAULT_GOAL := help

SOLUTION := SupportTicketSystem.slnx
API_PROJECT := SupportTicketSystem.Api
TEST_PROJECT := SupportTicket.Test

.PHONY: help
help: ## Show this help
	@grep -hE '^[a-zA-Z_-]+:.*?## ' $(MAKEFILE_LIST) \
		| awk 'BEGIN {FS = ":.*?## "}; {printf "  \033[36m%-10s\033[0m %s\n", $$1, $$2}'

.PHONY: format
format: ## Format every source file
	@./scripts/format.sh

.PHONY: check
check: ## Verify formatting without writing
	@./scripts/format-check.sh

.PHONY: build
build: ## Build the solution
	@dotnet build $(SOLUTION)

.PHONY: test
test: ## Run the tests
	@dotnet test $(TEST_PROJECT)

.PHONY: run
run: ## Start the api
	@dotnet run --project $(API_PROJECT)

.PHONY: clean
clean: ## Remove build output
	@dotnet clean $(SOLUTION)
