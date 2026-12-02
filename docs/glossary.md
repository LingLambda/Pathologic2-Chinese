# 术语表与译文风格

所有译者（含 AI 代理）必须遵守本表。旧译与本表冲突时以本表为准；`tools/l10n.py normalize` 会自动替换其中可机械替换的部分。

## 风格

- 标点使用全角：，。！？；：、（）。省略号一律 `……`，破折号一律 `——`，引号用 `“”`，引号内再引用用 `‘’`。
- 原文中的标记必须原样保留且数量一致：`<i>…</i>`、`<b>…</b>`、`<hotkey>…</hotkey>`、`<day>` 等占位符、`{UI.xxx}` 嵌套键、`<split=1.5>`、字面量 `\n`。不得新增原文没有的 `\n`。
- 方括号内的选项说明（如 `[let's talk]`）要翻译，保留方括号。
- `<empty>` 原样保留。
- 人物说话要有性格：草原人（族人、虫人）粗粝简短；孩子们说话孩子气、爱用外号；学者文雅、讲理性；审判官冷峻；坏格里夫一伙满口黑话。不要把所有人都翻成同一种书面腔。
- 信达雅：先忠实，再通顺，再求文采。俄语原文是创作语言，英译有出入时以俄文语义为准（但不要逐字直译俄语句法）。
- 不要在正文中加译注括号；旧译自加的 `<i>…</i>（草原语）` 式注释一律去掉，标记与原文保持一致。
- 草原语：整句草原语保留拉丁转写（如 `Bayarlaa.`、`Khaya dee.`），只把标点换成全角；夹在中文句子里的草原语称呼按下表意译（yargachin 开膛手、emshen/emch 郎中、khatangher 同胞、noukher 朋友），不要音译成汉字。
- 数字、单位保持阿拉伯数字（例如“343 人”）。

## 主角与称号

| 英文 | 中文 |
|---|---|
| Artemy Burakh | 阿泰米·布拉克 |
| Haruspex | 肠卜师 |
| Isidor Burakh | 伊西多·布拉克 |
| Daniil Dankovsky | 丹尼尔·丹考夫斯基 |
| Bachelor | 学者 |
| Clara / Klara | 克拉拉 |
| Changeling | 换生灵 |
| Aglaya Lilich | 阿格莱雅·莉莉奇 |
| Inquisitor | 审判官 |
| Mark Immortell | 马克·不朽者 |
| Executor | 执行者 |
| Tragedian | 悲剧演员 |
| Boatman | 摆渡人 |

## 城中人物

| 英文 | 中文 | 英文 | 中文 |
|---|---|---|---|
| Alexander Saburov | 亚历山大·萨布罗夫 | Katerina Saburova | 卡特琳娜·萨布罗娃 |
| Simon Kain | 西蒙·凯恩 | Georgiy Kain | 乔尔基·凯恩 |
| Victor Kain | 维克多·凯恩 | Maria Kaina | 玛利亚·凯恩娜 |
| Big Vlad / Vlad Olgimsky | 大维拉德 / 维拉德·奥吉姆斯基 | Young Vlad / Vlad the Younger | 小维拉德 |
| Capella (Victoria) | 卡佩拉（维多利亚） | Victoria Olgimskaya | 维多利亚·奥吉姆斯卡亚 |
| Eva Yan | 伊娃·杨 | Yulia Lyuricheva | 尤利娅·留里奇娃 |
| Anna Angel | 安娜·安吉尔 | Lara Ravel | 劳拉·拉薇尔 |
| Stakh Rubin | 斯塔克·鲁宾 | Peter / Andrey Stamatin | 彼得 / 安德烈·斯塔马丁 |
| Aspity (Sahba) | 艾斯佩蒂（萨巴） | Oyun | 傲云 |
| Taya Tycheek | 塔雅·泰吉 | Notkin | 诺克金 |
| Murky | 穆克 | Sticky | 史迪奇 |
| Grace | 格蕾丝 | Bad Grief | 坏格里夫 |
| Khan | 可汗 | Var | 老瓦 |
| Piecework | 匹斯沃克 | Shabnak | 刹那 |
| Barley the Barber | 理发师巴里 | Foreman | 工头 |

## 地点

| 英文 | 中文 | 英文 | 中文 |
|---|---|---|---|
| Town Hall | 市政厅 | Theatre | 剧院 |
| Cathedral | 大教堂 | Polyhedron | 多面体 |
| Abattoir (Olonngo) | 屠宰场（奥隆戈） | Termitary | 白蚁巢 |
| The Lump | 聚瘤堡 | The Crucible | 熔炉堡 |
| The Stillwater | 静水庄 | The Trammel | 量规阁 |
| The Willows | 绿柳庄 | The Rod | 戒尺堡 |
| The Shelter | 庇护所 | Soul-and-a-Half (Fortress) | 魂与半灵（堡垒） |
| Gorkhon (river) | 高洪河 | Station | 火车站 |
| Cemetery | 墓园 | Warehouses | 仓库区 |
| Broken Heart (pub) | 破碎之心 | Marble Nest | 大理石巢 |
| Shekhen | 沙肯 | Steppe | 草原 |

城区：Atrium 心房区、Backbone 脊柱区、Bridge Square 脑桥广场、Cape 岬角区、Chine 后脊区、Crude Sprawl 粗蔓区、Factory 工厂区、Flank 胁腹区、Gut 肠道区、Hindquarters 臀腿区、Marrow 骨髓区、Maw 瘤胃区、Skinners 皮革区、Spleen 脾脏区、Tanners 鞣皮区。

## 世界观词汇

| 英文 | 中文 | 英文 | 中文 |
|---|---|---|---|
| the Kin / Kin | 族人 | Worm(s) | 虫人 |
| Odongh | 人蠹 | Herb Bride | 草药新娘 |
| Mother Boddho | 博多母亲 | Suok | 苏克 |
| Lines | 准线 | Earth | 大地 |
| Menkhu | 萨满 | Blood-Kin | 血亲 |
| twyre | 鼓风草 | twyrine | 鼓风草酒 |
| Black / Blood / Brown Twyre | 黑 / 血 / 棕鼓风草 | Mistress (White Mistress) | 女祭司（白色女祭司） |
| Sand Pest | 沙疫 | Plague | 瘟疫 |
| Panacea | 万灵药 | Shmowder | 过家家粉 |
| Bull Project | 公牛计划 | Reflection | 内心反映 |
| Tincture | 酊剂 | Immunity | 免疫力 |
| Infection | 感染 | Exhaustion | 疲劳 / 精疲力竭 |
| Hunger | 饥饿 | Thirst | 口渴 |
| Reputation | 声望 | Barter | 以物易物 |
| Kids / urchins | 孩子们 / 流浪儿 | Dream Mistresses | 梦之女祭司 |
| Inquisitorial Coupon | 审判官粮票 | Gumstone | 牙龈石 |
| Bone / Blood / Nerve Layer | 骨层 / 血层 / 神经层 | Stamina | 气息 |
| Oneirotects | 梦构师 | Focus（Внутренний Покой） | 内在安宁 |
| Warrens（Солонка，字幕里的地名） | 盐窟 | Albino / Whiteskin | 白化者 |
| Bos Turokh | 博斯·图罗赫 | shabnak-adyg | 刹那-艾丹 |
| udurgh | 乌杜尔格 | Boös（称号） | 牛老大 |
| Cub（劳拉等对阿泰米的称呼） | 熊仔 | Jester（诺克金的半灵） | 小丑 |
| Grumby（穆克的狗，Буква） | 字母 | Tower（孩子们对多面体的称呼） | 高塔 |
| Warden（Служитель） | 侍奉者 | Ragi Barrow | 拉吉古冢 |
| Rat Prophet | 老鼠先知 | Eagle Mother | 鹰母 |
| Talon / Beak（坏格里夫手下） | 利爪 / 尖喙 | orderlies（мортусы） | 护工 |
| Apostate | 叛教者 | Goldbull（Авроксы） | 原牛 |
| Mother Superior | 超凡之母 | Inquisition | 审判庭 |
| Fat Vlad（Толстый Влад，大维拉德的诨名） | 胖维拉德 | the Fund（фонд） | 基金 |
| Middle / Upper / Lower Town | 中城区 / 上城区 / 下城区 | the Basket（Корзинка） | 篮子 |
| Patches（Починка） | 破烂儿 | swevery（савьюр） | 赛薇 |
| erdem（对学者的称呼） | 学究 | oynon | 大夫 |
| esegher | 前辈 | chimera（химера） | 嵌合体 |
| Smartass（克拉拉对学者的外号） | 聪明蛋 | Overseer Tycheek | 领班泰吉 |
| Mistress Sand Plague | 沙疫夫人 | Phlegm / Wind / Bile Nyespa | 痰之 / 风之 / 胆之涅斯帕 |
| Dove（Горлица，孩子外号） | 斑鸠 | tagloor | 命运共同体 |
| Warren(s)（Короб，白蚁巢一带，≠ Солонка） | 椟匮 | Sahba Usp'tae（Успине，族名；≠ 城里人叫的 Aspity / Оспина） | 萨巴·乌斯普泰 |
| Judge（乔尔基·凯恩的称号） | 法官 | Gullet / Guzzle | 狼吞河 / 虎咽河 |
| Tot（Малыш）/ Teensy / Goose（孩子外号） | 小不点 / 小豆丁 / 大鹅 | Finch / Strain（孩子外号） | 灰雀 / 痛儿 |
| Dandy / Catnip（孩子外号） | 公子哥 / 猫薄荷 | Scout（Посыльный） | 信使 |
| Measly（Ячмень，孩子外号） | 麦粒儿 | Kindred（Кровный，傲云与阿泰米互称） | 亲族 |
| healer（лекарь，对阿泰米的称呼） | 郎中 | sawbones（костоправ） | 接骨匠 |
| leash（物品） | 皮带 | Turner（крутилка） | 运转器 |
| udhar（音译例外，沿用） | 乌哈 | Pigeon（不是 Dove） | 鸽子 |
| Bone Stake Lot（Пустырь Костного Столба） | 骨桩场 | Detractor（Обличитель / Обличительница） | 揭发者 |
| pathoanatomist（патологоанатом） | 病理解剖学家 | caretaker（格蕾丝，Смотрительница кладбища） | 守墓人 |
| a public Fund（общий Фонд） | 公共基金（专指 the Fund 时用“基金”） | | |

句中草原语称呼的补充意译：khayaala 亲人、kholboön 弟兄、basaghan 姑娘、tenegh 傻瓜、akhar 小子、esegher 前辈。整句草原语、感叹词（Be khara、Bayarlaa、Unente 等），以及对白正在讨论这个词本身的含义时，保留拉丁转写。

萨布罗夫的头衔（俄 комендант，英 governor）统一为“城防司令”。地名、建筑名在界面（`{Building.*}`）、任务和对白中必须一致，以上表为准。
