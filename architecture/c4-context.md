# ForgeOS: System Context (C4 level 1)

```mermaid
flowchart LR
    %% People (left side)
    padmin["🛠️ Platform Admin<br/>Adds companies"]
    tadmin["👤 Tenant Admin<br/>Manages users and machines"]
    pm["📊 Plant Manager<br/>Watches machine health"]
    planner["🗓️ Planner<br/>Turns alerts into work orders"]
    tech["👷 Technician<br/>Fixes machines, logs hours and parts"]
    fin["💰 Finance Clerk<br/>Turns repair costs into invoices"]
    machines["⚙️ Machines / edge gateways<br/>(outside system)"]

    %% The system we build (one box)
    forgeos[["🏭 ForgeOS<br/>Smart maintenance platform"]]

    %% Outside systems (right side)
    idp["🔐 Identity provider<br/>Keycloak / Cognito (outside system)"]
    email["📧 Email service<br/>Amazon SES (outside system)"]
    llm["🤖 LLM provider<br/>Bedrock / Ollama (outside system)"]
    customer["🏢 Customer<br/>Sunrise Bottling, receives invoices"]

    %% Arrows into ForgeOS
    padmin -- "onboards companies" --> forgeos
    tadmin -- "sets up users and sites" --> forgeos
    pm -- "views OEE, sets alert rules" --> forgeos
    planner -- "plans repairs" --> forgeos
    tech -- "sees jobs, logs work" --> forgeos
    fin -- "creates invoices" --> forgeos
    machines -- "sends readings (MQTT)" --> forgeos

    %% Arrows out of ForgeOS
    forgeos -- "checks login (OIDC)" --> idp
    forgeos -- "sends invoices and alerts" --> email
    forgeos -- "asks repair questions" --> llm
    email -- "delivers invoice" --> customer
```