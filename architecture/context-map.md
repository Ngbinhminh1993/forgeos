# ForgeOS: Context Map (bounded contexts)

Dashed arrow = event (fire and forget). Solid arrow = call (ask and wait).

```mermaid
flowchart LR
    portal["🖥️ Portal (Angular)<br/>screens only"]

    subgraph forgeos["🏭 ForgeOS"]
        tenancy["🔐 Tenancy & Identity<br/>.NET"]
        assets["⚙️ Asset Management<br/>.NET"]
        telemetry["📡 Telemetry & Edge<br/>Go"]
        alerts["🚨 Monitoring & Alerts<br/>.NET"]
        maint["🔧 Maintenance & Work Orders<br/>.NET"]
        finance["💰 Finance<br/>.NET"]
        ai["🤖 Intelligence / AI<br/>Python"]
    end

    %% Events (dashed): "this happened"
    telemetry -. "ThresholdBreached (event)" .-> alerts
    telemetry -. "readings (event)" .-> ai
    ai -. "AnomalyDetected (event)" .-> alerts
    alerts -. "AlertRaised (event)" .-> maint
    maint -. "WorkOrderCompleted (event)" .-> finance

    %% Calls (solid): "give me this now"
    alerts -- "which machine owns this device? (call)" --> assets
    maint -- "which tenant (company)? (all areas, call)" --> tenancy
    portal -- "uses the APIs (Application Programming Interfaces)" --> forgeos
```