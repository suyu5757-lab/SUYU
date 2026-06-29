```mermaid
flowchart TD
    A["① 脚本 / 分镜<br/>video-script-storyboard"] --> B["② 资产总调度<br/>video-asset-regulator"]

    B --> C{"③ 基础资产是否齐备？"}

    C -- "缺角色" --> C1["角色资产<br/>video-character-design-director"]
    C -- "缺场景" --> C2["场景资产<br/>video-scene-design-director"]
    C -- "缺道具" --> C3["道具资产<br/>video-prop-design-director"]

    C1 --> B
    C2 --> B
    C3 --> B

    C -- "基础资产齐备" --> D{"④ 是否需要视频级融合？"}

    D -- "需要融合" --> E["视频融合生产<br/>video-fusion-production-director"]
    E --> B

    D -- "不需要 / 融合已完成" --> F["⑤ 镜头导演<br/>video-shot-director"]

    F --> G["⑥ Seedance / Jimeng 中文包装<br/>seedance-shot-packager"]

    G --> H["⑦ 用户复制中文 Prompt<br/>上传 @Image / @Video / @Audio"]

    H --> I["⑧ Seedance / Jimeng 生成视频"]

    I --> J["⑨ 生成结果 QA<br/>video-shot-director"]

    J --> K{"⑩ 是否通过？"}

    K -- "通过" --> L["进入剪辑 / 下一镜头"]

    K -- "不通过" --> M["返修判断<br/>重试 / 拆镜 / 回修资产"]
    M --> B
```
