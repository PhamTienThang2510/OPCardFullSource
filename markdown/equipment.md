# Trang bị — dữ liệu gốc M17

Tài liệu đối chiếu để chủ dự án duyệt trước khi áp dụng vào OPCard.
Đường dẫn nguồn tính từ thư mục Lua src. JSON giữ khóa bản ghi, tên trường và giá trị từ công cụ giải mã của repo.

## TAB_EquipSuite

Nguồn dataen/TAB_EquipSuite_1.lua.bytes. Khối JSON có **11 bản ghi**.

| ID | Quality | Star | u_Suite |
| --- | --- | --- | --- |
| 303 | 3 | 3 | [[2,10,200],[3,11,300],[4,10,100]] |
| 401 | 4 | 1 | [[2,10,400],[3,11,500],[4,10,200]] |
| 402 | 4 | 2 | [[2,10,500],[3,11,700],[4,10,400]] |
| 403 | 4 | 3 | [[2,10,700],[3,11,900],[4,10,400]] |
| 404 | 4 | 4 | [[2,10,800],[3,11,1100],[4,10,500]] |
| 501 | 5 | 1 | [[2,10,1000],[3,11,1300],[4,10,500]] |
| 502 | 5 | 2 | [[2,10,1100],[3,11,1500],[4,10,600]] |
| 503 | 5 | 3 | [[2,10,1200],[3,11,1700],[4,10,700]] |
| 504 | 5 | 4 | [[2,10,1400],[3,11,1900],[4,10,700]] |
| 505 | 5 | 5 | [[2,10,1500],[3,11,2000],[4,10,800]] |
| 506 | 5 | 6 | [[2,10,1600],[3,11,2100],[4,10,800]] |

~~~json
{
  "303": {"Quality":3,"Star":3,"u_Suite":[[2,10,200],[3,11,300],[4,10,100]]},
  "401": {"Quality":4,"Star":1,"u_Suite":[[2,10,400],[3,11,500],[4,10,200]]},
  "402": {"Quality":4,"Star":2,"u_Suite":[[2,10,500],[3,11,700],[4,10,400]]},
  "403": {"Quality":4,"Star":3,"u_Suite":[[2,10,700],[3,11,900],[4,10,400]]},
  "404": {"Quality":4,"Star":4,"u_Suite":[[2,10,800],[3,11,1100],[4,10,500]]},
  "501": {"Quality":5,"Star":1,"u_Suite":[[2,10,1000],[3,11,1300],[4,10,500]]},
  "502": {"Quality":5,"Star":2,"u_Suite":[[2,10,1100],[3,11,1500],[4,10,600]]},
  "503": {"Quality":5,"Star":3,"u_Suite":[[2,10,1200],[3,11,1700],[4,10,700]]},
  "504": {"Quality":5,"Star":4,"u_Suite":[[2,10,1400],[3,11,1900],[4,10,700]]},
  "505": {"Quality":5,"Star":5,"u_Suite":[[2,10,1500],[3,11,2000],[4,10,800]]},
  "506": {"Quality":5,"Star":6,"u_Suite":[[2,10,1600],[3,11,2100],[4,10,800]]}
}
~~~

## TAB_EquipComp

Nguồn dataen/TAB_EquipComp_1.lua.bytes. Khối JSON có **64 bản ghi**.

| ID | NeedNum | NeeditemId | u_Consume | Type |
| --- | --- | --- | --- | --- |
| 1400102 | 3 | 1400101 | [[8001,1056]] | 1 |
| 1400103 | 3 | 1400102 | [[8001,2323]] | 1 |
| 1400104 | 3 | 1400103 | [[8001,4994]] | 1 |
| 1400105 | 3 | 1400104 | [[8001,10487]] | 1 |
| 1400106 | 3 | 1400105 | [[8001,21498]] | 1 |
| 1400107 | 3 | 1400106 | [[8001,42996]] | 1 |
| 1400108 | 3 | 1400107 | [[8001,83842]] | 1 |
| 1400109 | 3 | 1400108 | [[8001,156784]] | 1 |
| 1400110 | 3 | 1400109 | [[8001,285346]] | 1 |
| 1400111 | 3 | 1400110 | [[8001,485088]] | 1 |
| 1400112 | 3 | 1400111 | [[8001,771289]] | 1 |
| 1400113 | 3 | 1400112 | [[8001,1164646]] | 1 |
| 1400114 | 3 | 1400113 | [[8001,1700383]] | 1 |
| 1400115 | 3 | 1400114 | [[8001,2380536]] | 1 |
| 1400116 | 3 | 1400115 | [[8001,3213723]] | 1 |
| 1400202 | 3 | 1400201 | [[8001,1056]] | 1 |
| 1400203 | 3 | 1400202 | [[8001,2323]] | 1 |
| 1400204 | 3 | 1400203 | [[8001,4994]] | 1 |
| 1400205 | 3 | 1400204 | [[8001,10487]] | 1 |
| 1400206 | 3 | 1400205 | [[8001,21498]] | 1 |
| 1400207 | 3 | 1400206 | [[8001,42996]] | 1 |
| 1400208 | 3 | 1400207 | [[8001,83842]] | 1 |
| 1400209 | 3 | 1400208 | [[8001,156784]] | 1 |
| 1400210 | 3 | 1400209 | [[8001,285346]] | 1 |
| 1400211 | 3 | 1400210 | [[8001,485088]] | 1 |
| 1400212 | 3 | 1400211 | [[8001,771289]] | 1 |
| 1400213 | 3 | 1400212 | [[8001,1164646]] | 1 |
| 1400214 | 3 | 1400213 | [[8001,1700383]] | 1 |
| 1400215 | 3 | 1400214 | [[8001,2380536]] | 1 |
| 1400216 | 3 | 1400215 | [[8001,3213723]] | 1 |
| 1400302 | 3 | 1400301 | [[8001,1056]] | 1 |
| 1400303 | 3 | 1400302 | [[8001,2323]] | 1 |
| 1400304 | 3 | 1400303 | [[8001,4994]] | 1 |
| 1400305 | 3 | 1400304 | [[8001,10487]] | 1 |
| 1400306 | 3 | 1400305 | [[8001,21498]] | 1 |
| 1400307 | 3 | 1400306 | [[8001,42996]] | 1 |
| 1400308 | 3 | 1400307 | [[8001,83842]] | 1 |
| 1400309 | 3 | 1400308 | [[8001,156784]] | 1 |
| 1400310 | 3 | 1400309 | [[8001,285346]] | 1 |
| 1400311 | 3 | 1400310 | [[8001,485088]] | 1 |
| 1400312 | 3 | 1400311 | [[8001,771289]] | 1 |
| 1400313 | 3 | 1400312 | [[8001,1164646]] | 1 |
| 1400314 | 3 | 1400313 | [[8001,1700383]] | 1 |
| 1400315 | 3 | 1400314 | [[8001,2380536]] | 1 |
| 1400316 | 3 | 1400315 | [[8001,3213723]] | 1 |
| 1400402 | 3 | 1400401 | [[8001,1056]] | 1 |
| 1400403 | 3 | 1400402 | [[8001,2323]] | 1 |
| 1400404 | 3 | 1400403 | [[8001,4994]] | 1 |
| 1400405 | 3 | 1400404 | [[8001,10487]] | 1 |
| 1400406 | 3 | 1400405 | [[8001,21498]] | 1 |
| 1400407 | 3 | 1400406 | [[8001,42996]] | 1 |
| 1400408 | 3 | 1400407 | [[8001,83842]] | 1 |
| 1400409 | 3 | 1400408 | [[8001,156784]] | 1 |
| 1400410 | 3 | 1400409 | [[8001,285346]] | 1 |
| 1400411 | 3 | 1400410 | [[8001,485088]] | 1 |
| 1400412 | 3 | 1400411 | [[8001,771289]] | 1 |
| 1400413 | 3 | 1400412 | [[8001,1164646]] | 1 |
| 1400414 | 3 | 1400413 | [[8001,1700383]] | 1 |
| 1400415 | 3 | 1400414 | [[8001,2380536]] | 1 |
| 1400416 | 3 | 1400415 | [[8001,3213723]] | 1 |
| 1400117 | 3 | 1400116 | [[8001,1164646]] | 2 |
| 1400317 | 3 | 1400316 | [[8001,1700383]] | 2 |
| 1400217 | 3 | 1400216 | [[8001,2380536]] | 2 |
| 1400417 | 3 | 1400416 | [[8001,3213723]] | 2 |

~~~json
{
  "1400102": {"NeedNum":3,"u_Consume":[[8001,1056]],"NeeditemId":1400101,"Type":1},
  "1400103": {"NeedNum":3,"u_Consume":[[8001,2323]],"NeeditemId":1400102,"Type":1},
  "1400104": {"NeedNum":3,"u_Consume":[[8001,4994]],"NeeditemId":1400103,"Type":1},
  "1400105": {"NeedNum":3,"u_Consume":[[8001,10487]],"NeeditemId":1400104,"Type":1},
  "1400106": {"NeedNum":3,"u_Consume":[[8001,21498]],"NeeditemId":1400105,"Type":1},
  "1400107": {"NeedNum":3,"u_Consume":[[8001,42996]],"NeeditemId":1400106,"Type":1},
  "1400108": {"NeedNum":3,"u_Consume":[[8001,83842]],"NeeditemId":1400107,"Type":1},
  "1400109": {"NeedNum":3,"u_Consume":[[8001,156784]],"NeeditemId":1400108,"Type":1},
  "1400110": {"NeedNum":3,"u_Consume":[[8001,285346]],"NeeditemId":1400109,"Type":1},
  "1400111": {"NeedNum":3,"u_Consume":[[8001,485088]],"NeeditemId":1400110,"Type":1},
  "1400112": {"NeedNum":3,"u_Consume":[[8001,771289]],"NeeditemId":1400111,"Type":1},
  "1400113": {"NeedNum":3,"u_Consume":[[8001,1164646]],"NeeditemId":1400112,"Type":1},
  "1400114": {"NeedNum":3,"u_Consume":[[8001,1700383]],"NeeditemId":1400113,"Type":1},
  "1400115": {"NeedNum":3,"u_Consume":[[8001,2380536]],"NeeditemId":1400114,"Type":1},
  "1400116": {"NeedNum":3,"u_Consume":[[8001,3213723]],"NeeditemId":1400115,"Type":1},
  "1400202": {"NeedNum":3,"u_Consume":[[8001,1056]],"NeeditemId":1400201,"Type":1},
  "1400203": {"NeedNum":3,"u_Consume":[[8001,2323]],"NeeditemId":1400202,"Type":1},
  "1400204": {"NeedNum":3,"u_Consume":[[8001,4994]],"NeeditemId":1400203,"Type":1},
  "1400205": {"NeedNum":3,"u_Consume":[[8001,10487]],"NeeditemId":1400204,"Type":1},
  "1400206": {"NeedNum":3,"u_Consume":[[8001,21498]],"NeeditemId":1400205,"Type":1},
  "1400207": {"NeedNum":3,"u_Consume":[[8001,42996]],"NeeditemId":1400206,"Type":1},
  "1400208": {"NeedNum":3,"u_Consume":[[8001,83842]],"NeeditemId":1400207,"Type":1},
  "1400209": {"NeedNum":3,"u_Consume":[[8001,156784]],"NeeditemId":1400208,"Type":1},
  "1400210": {"NeedNum":3,"u_Consume":[[8001,285346]],"NeeditemId":1400209,"Type":1},
  "1400211": {"NeedNum":3,"u_Consume":[[8001,485088]],"NeeditemId":1400210,"Type":1},
  "1400212": {"NeedNum":3,"u_Consume":[[8001,771289]],"NeeditemId":1400211,"Type":1},
  "1400213": {"NeedNum":3,"u_Consume":[[8001,1164646]],"NeeditemId":1400212,"Type":1},
  "1400214": {"NeedNum":3,"u_Consume":[[8001,1700383]],"NeeditemId":1400213,"Type":1},
  "1400215": {"NeedNum":3,"u_Consume":[[8001,2380536]],"NeeditemId":1400214,"Type":1},
  "1400216": {"NeedNum":3,"u_Consume":[[8001,3213723]],"NeeditemId":1400215,"Type":1},
  "1400302": {"NeedNum":3,"u_Consume":[[8001,1056]],"NeeditemId":1400301,"Type":1},
  "1400303": {"NeedNum":3,"u_Consume":[[8001,2323]],"NeeditemId":1400302,"Type":1},
  "1400304": {"NeedNum":3,"u_Consume":[[8001,4994]],"NeeditemId":1400303,"Type":1},
  "1400305": {"NeedNum":3,"u_Consume":[[8001,10487]],"NeeditemId":1400304,"Type":1},
  "1400306": {"NeedNum":3,"u_Consume":[[8001,21498]],"NeeditemId":1400305,"Type":1},
  "1400307": {"NeedNum":3,"u_Consume":[[8001,42996]],"NeeditemId":1400306,"Type":1},
  "1400308": {"NeedNum":3,"u_Consume":[[8001,83842]],"NeeditemId":1400307,"Type":1},
  "1400309": {"NeedNum":3,"u_Consume":[[8001,156784]],"NeeditemId":1400308,"Type":1},
  "1400310": {"NeedNum":3,"u_Consume":[[8001,285346]],"NeeditemId":1400309,"Type":1},
  "1400311": {"NeedNum":3,"u_Consume":[[8001,485088]],"NeeditemId":1400310,"Type":1},
  "1400312": {"NeedNum":3,"u_Consume":[[8001,771289]],"NeeditemId":1400311,"Type":1},
  "1400313": {"NeedNum":3,"u_Consume":[[8001,1164646]],"NeeditemId":1400312,"Type":1},
  "1400314": {"NeedNum":3,"u_Consume":[[8001,1700383]],"NeeditemId":1400313,"Type":1},
  "1400315": {"NeedNum":3,"u_Consume":[[8001,2380536]],"NeeditemId":1400314,"Type":1},
  "1400316": {"NeedNum":3,"u_Consume":[[8001,3213723]],"NeeditemId":1400315,"Type":1},
  "1400402": {"NeedNum":3,"u_Consume":[[8001,1056]],"NeeditemId":1400401,"Type":1},
  "1400403": {"NeedNum":3,"u_Consume":[[8001,2323]],"NeeditemId":1400402,"Type":1},
  "1400404": {"NeedNum":3,"u_Consume":[[8001,4994]],"NeeditemId":1400403,"Type":1},
  "1400405": {"NeedNum":3,"u_Consume":[[8001,10487]],"NeeditemId":1400404,"Type":1},
  "1400406": {"NeedNum":3,"u_Consume":[[8001,21498]],"NeeditemId":1400405,"Type":1},
  "1400407": {"NeedNum":3,"u_Consume":[[8001,42996]],"NeeditemId":1400406,"Type":1},
  "1400408": {"NeedNum":3,"u_Consume":[[8001,83842]],"NeeditemId":1400407,"Type":1},
  "1400409": {"NeedNum":3,"u_Consume":[[8001,156784]],"NeeditemId":1400408,"Type":1},
  "1400410": {"NeedNum":3,"u_Consume":[[8001,285346]],"NeeditemId":1400409,"Type":1},
  "1400411": {"NeedNum":3,"u_Consume":[[8001,485088]],"NeeditemId":1400410,"Type":1},
  "1400412": {"NeedNum":3,"u_Consume":[[8001,771289]],"NeeditemId":1400411,"Type":1},
  "1400413": {"NeedNum":3,"u_Consume":[[8001,1164646]],"NeeditemId":1400412,"Type":1},
  "1400414": {"NeedNum":3,"u_Consume":[[8001,1700383]],"NeeditemId":1400413,"Type":1},
  "1400415": {"NeedNum":3,"u_Consume":[[8001,2380536]],"NeeditemId":1400414,"Type":1},
  "1400416": {"NeedNum":3,"u_Consume":[[8001,3213723]],"NeeditemId":1400415,"Type":1},
  "1400117": {"NeedNum":3,"u_Consume":[[8001,1164646]],"NeeditemId":1400116,"Type":2},
  "1400317": {"NeedNum":3,"u_Consume":[[8001,1700383]],"NeeditemId":1400316,"Type":2},
  "1400217": {"NeedNum":3,"u_Consume":[[8001,2380536]],"NeeditemId":1400216,"Type":2},
  "1400417": {"NeedNum":3,"u_Consume":[[8001,3213723]],"NeeditemId":1400416,"Type":2}
}
~~~

## TAB_Item

Nguồn dataen/TAB_Item_1.lua.bytes, dataen/TAB_Item_2.lua.bytes. Khối JSON có **69 bản ghi**.

Trích đủ các mục ItemType 4001–4004 từ 2.562 bản ghi TAB_Item. Bốn mã này cũng có trong u_Equip của tướng mẫu ID 10360.

~~~json
{
  "1400101": {"s_Name":"Tattered Headscarf","s_Describe":"The basic gear for overseas missions, though outdated, is practical.","Quality":0,"Star":1,"HeroRace":0,"ItemEffect":0,"ItemType":4001,"ButtonType":1,"Sequence":1,"Icon":1400101,"UseLevel":0,"u_SourceID":[1],"SellPrice":250,"Stack":0,"DropID":0,"u_GiftItem":[],"SkillID":0,"u_ComposeID":[],"u_AttributeID":[[7,44]],"RuneAttId":0,"u_Decompose":[[]],"HeroID":0,"UseID":0,"ProductID":0,"u_HangupTime":[],"s_TypeDesc":"Hats","s_UseDesc":"Bonus Stats","HandbookDisplay":0,"s_RuneDisplay":"TBD","u_SkinID":[],"Twinkle":0,"u_DesId":[],"TotemID":0,"CardId":0,"equipnum":1},
  "1400102": {"s_Name":"Sailor Headscarf","s_Describe":"The primary duty of a sailor is to handle the ship's routine maintenance, which, though seemingly mundane, is actually crucial.","Quality":1,"Star":1,"HeroRace":0,"ItemEffect":0,"ItemType":4001,"ButtonType":1,"Sequence":5,"Icon":1400102,"UseLevel":0,"u_SourceID":[1],"SellPrice":500,"Stack":0,"DropID":0,"u_GiftItem":[],"SkillID":0,"u_ComposeID":[],"u_AttributeID":[[7,53]],"RuneAttId":0,"u_Decompose":[[]],"HeroID":0,"UseID":0,"ProductID":0,"u_HangupTime":[],"s_TypeDesc":"Hats","s_UseDesc":"Bonus Stats","HandbookDisplay":0,"s_RuneDisplay":"TBD","u_SkinID":[],"Twinkle":0,"u_DesId":[],"TotemID":0,"CardId":0,"equipnum":1},
  "1400103": {"s_Name":"Desert Headscarf","s_Describe":"Tailored for the hot desert climate, the clothes can keep you from getting sunburnt.","Quality":2,"Star":1,"HeroRace":0,"ItemEffect":0,"ItemType":4001,"ButtonType":1,"Sequence":9,"Icon":1400103,"UseLevel":0,"u_SourceID":[1],"SellPrice":1000,"Stack":0,"DropID":0,"u_GiftItem":[],"SkillID":0,"u_ComposeID":[],"u_AttributeID":[[7,89]],"RuneAttId":0,"u_Decompose":[[]],"HeroID":0,"UseID":0,"ProductID":0,"u_HangupTime":[],"s_TypeDesc":"Hats","s_UseDesc":"Bonus Stats","HandbookDisplay":0,"s_RuneDisplay":"TBD","u_SkinID":[],"Twinkle":0,"u_DesId":[],"TotemID":0,"CardId":0,"equipnum":1},
  "1400104": {"s_Name":"Moos Headscarf","s_Describe":"A garment made with superior materials that only the wealthy of Arabasta can afford.","Quality":2,"Star":2,"HeroRace":0,"ItemEffect":0,"ItemType":4001,"ButtonType":1,"Sequence":13,"Icon":1400104,"UseLevel":0,"u_SourceID":[1],"SellPrice":2000,"Stack":0,"DropID":0,"u_GiftItem":[],"SkillID":0,"u_ComposeID":[],"u_AttributeID":[[7,114]],"RuneAttId":0,"u_Decompose":[[]],"HeroID":0,"UseID":0,"ProductID":0,"u_HangupTime":[],"s_TypeDesc":"Hats","s_UseDesc":"Bonus Stats","HandbookDisplay":0,"s_RuneDisplay":"TBD","u_SkinID":[],"Twinkle":0,"u_DesId":[],"TotemID":0,"CardId":0,"equipnum":1},
  "1400105": {"s_Name":"Craftsman Hat","s_Describe":"The efforts of the craftsmen are absolutely essential in enabling ships to sail further.","Quality":3,"Star":1,"HeroRace":0,"ItemEffect":0,"ItemType":4001,"ButtonType":1,"Sequence":17,"Icon":1400105,"UseLevel":0,"u_SourceID":[1],"SellPrice":4500,"Stack":0,"DropID":0,"u_GiftItem":[],"SkillID":0,"u_ComposeID":[],"u_AttributeID":[[7,224]],"RuneAttId":0,"u_Decompose":[[]],"HeroID":0,"UseID":0,"ProductID":0,"u_HangupTime":[],"s_TypeDesc":"Hats","s_UseDesc":"Bonus Stats","HandbookDisplay":0,"s_RuneDisplay":"TBD","u_SkinID":[],"Twinkle":0,"u_DesId":[],"TotemID":0,"CardId":0,"equipnum":1},
  "1400106": {"s_Name":"Worker Hat","s_Describe":"The Galley-La Company in Water 7 is rumored to have the best shipwrights in the world.","Quality":3,"Star":2,"HeroRace":0,"ItemEffect":0,"ItemType":4001,"ButtonType":1,"Sequence":21,"Icon":1400106,"UseLevel":0,"u_SourceID":[1],"SellPrice":7500,"Stack":0,"DropID":0,"u_GiftItem":[],"SkillID":0,"u_ComposeID":[],"u_AttributeID":[[7,289]],"RuneAttId":0,"u_Decompose":[[]],"HeroID":0,"UseID":0,"ProductID":0,"u_HangupTime":[],"s_TypeDesc":"Hats","s_UseDesc":"Bonus Stats","HandbookDisplay":0,"s_RuneDisplay":"TBD","u_SkinID":[],"Twinkle":0,"u_DesId":[],"TotemID":0,"CardId":0,"equipnum":1},
  "1400107": {"s_Name":"Elite Hat","s_Describe":"Only the cream of the crop deserves to wear this uniform.","Quality":3,"Star":3,"HeroRace":0,"ItemEffect":0,"ItemType":4001,"ButtonType":1,"Sequence":25,"Icon":1400107,"UseLevel":0,"u_SourceID":[1],"SellPrice":12500,"Stack":0,"DropID":0,"u_GiftItem":[],"SkillID":0,"u_ComposeID":[],"u_AttributeID":[[7,356]],"RuneAttId":0,"u_Decompose":[[]],"HeroID":0,"UseID":0,"ProductID":0,"u_HangupTime":[],"s_TypeDesc":"Hats","s_UseDesc":"Bonus Stats","HandbookDisplay":0,"s_RuneDisplay":"TBD","u_SkinID":[],"Twinkle":0,"u_DesId":[],"TotemID":0,"CardId":0,"equipnum":1},
  "1400108": {"s_Name":"Mariner Hat","s_Describe":"The most vital member on a ship is the navigator, who's responsible for the vessel's direction and safety.","Quality":4,"Star":1,"HeroRace":0,"ItemEffect":0,"ItemType":4001,"ButtonType":1,"Sequence":29,"Icon":1400108,"UseLevel":0,"u_SourceID":[1],"SellPrice":21500,"Stack":0,"DropID":0,"u_GiftItem":[],"SkillID":0,"u_ComposeID":[],"u_AttributeID":[[7,547]],"RuneAttId":0,"u_Decompose":[[]],"HeroID":0,"UseID":0,"ProductID":0,"u_HangupTime":[],"s_TypeDesc":"Hats","s_UseDesc":"Bonus Stats","HandbookDisplay":0,"s_RuneDisplay":"TBD","u_SkinID":[],"Twinkle":0,"u_DesId":[],"TotemID":0,"CardId":0,"equipnum":1},
  "1400109": {"s_Name":"Pioneer Hat","s_Describe":"Pioneers are the sharp swords on the battlefield, rapidly charging the enemy to split the battle zone.","Quality":4,"Star":2,"HeroRace":0,"ItemEffect":0,"ItemType":4001,"ButtonType":1,"Sequence":33,"Icon":1400109,"UseLevel":0,"u_SourceID":[1],"SellPrice":36500,"Stack":0,"DropID":0,"u_GiftItem":[],"SkillID":0,"u_ComposeID":[],"u_AttributeID":[[7,665]],"RuneAttId":0,"u_Decompose":[[]],"HeroID":0,"UseID":0,"ProductID":0,"u_HangupTime":[],"s_TypeDesc":"Hats","s_UseDesc":"Bonus Stats","HandbookDisplay":0,"s_RuneDisplay":"TBD","u_SkinID":[],"Twinkle":0,"u_DesId":[],"TotemID":0,"CardId":0,"equipnum":1},
  "1400110": {"s_Name":"Escort Hat","s_Describe":"Celestial Dragons are always accompanied by numerous marines and guards.","Quality":4,"Star":3,"HeroRace":0,"ItemEffect":0,"ItemType":4001,"ButtonType":1,"Sequence":37,"Icon":1400110,"UseLevel":0,"u_SourceID":[1],"SellPrice":62500,"Stack":0,"DropID":0,"u_GiftItem":[],"SkillID":0,"u_ComposeID":[],"u_AttributeID":[[7,784]],"RuneAttId":0,"u_Decompose":[[]],"HeroID":0,"UseID":0,"ProductID":0,"u_HangupTime":[],"s_TypeDesc":"Hats","s_UseDesc":"Bonus Stats","HandbookDisplay":0,"s_RuneDisplay":"TBD","u_SkinID":[],"Twinkle":0,"u_DesId":[],"TotemID":0,"CardId":0,"equipnum":1},
  "1400111": {"s_Name":"Agent Hat","s_Describe":"An agent organization trained by the World Government, involved in all sorts of clandestine operations.","Quality":4,"Star":4,"HeroRace":0,"ItemEffect":0,"ItemType":4001,"ButtonType":1,"Sequence":41,"Icon":1400111,"UseLevel":0,"u_SourceID":[1],"SellPrice":105000,"Stack":0,"DropID":0,"u_GiftItem":[],"SkillID":0,"u_ComposeID":[],"u_AttributeID":[[7,896]],"RuneAttId":0,"u_Decompose":[[]],"HeroID":0,"UseID":0,"ProductID":0,"u_HangupTime":[],"s_TypeDesc":"Hats","s_UseDesc":"Bonus Stats","HandbookDisplay":0,"s_RuneDisplay":"TBD","u_SkinID":[],"Twinkle":0,"u_DesId":[],"TotemID":0,"CardId":0,"equipnum":1},
  "1400112": {"s_Name":"Gentleman Hat","s_Describe":"Keeping his gentlemanly elegance and politeness at all times is Sanji's personal code of conduct.","Quality":5,"Star":1,"HeroRace":0,"ItemEffect":105,"ItemType":4001,"ButtonType":1,"Sequence":45,"Icon":1400112,"UseLevel":0,"u_SourceID":[1],"SellPrice":175000,"Stack":0,"DropID":0,"u_GiftItem":[],"SkillID":0,"u_ComposeID":[],"u_AttributeID":[[7,1205]],"RuneAttId":0,"u_Decompose":[[]],"HeroID":0,"UseID":0,"ProductID":0,"u_HangupTime":[],"s_TypeDesc":"Hats","s_UseDesc":"Bonus Stats","HandbookDisplay":0,"s_RuneDisplay":"TBD","u_SkinID":[],"Twinkle":1,"u_DesId":[],"TotemID":0,"CardId":0,"equipnum":1},
  "1400113": {"s_Name":"Artist Hat","s_Describe":"Even in the Great Era of Piracy, people haven't stopped pursuing art.","Quality":5,"Star":2,"HeroRace":0,"ItemEffect":105,"ItemType":4001,"ButtonType":1,"Sequence":49,"Icon":1400113,"UseLevel":0,"u_SourceID":[1],"SellPrice":290000,"Stack":0,"DropID":0,"u_GiftItem":[],"SkillID":0,"u_ComposeID":[],"u_AttributeID":[[7,1475]],"RuneAttId":0,"u_Decompose":[[]],"HeroID":0,"UseID":0,"ProductID":0,"u_HangupTime":[],"s_TypeDesc":"Hats","s_UseDesc":"Bonus Stats","HandbookDisplay":0,"s_RuneDisplay":"TBD","u_SkinID":[],"Twinkle":1,"u_DesId":[],"TotemID":0,"CardId":0,"equipnum":1},
  "1400114": {"s_Name":"Authority Hat","s_Describe":"The Celestial Dragons rule over the World Government, enjoying every perk under the sun.","Quality":5,"Star":3,"HeroRace":0,"ItemEffect":105,"ItemType":4001,"ButtonType":1,"Sequence":53,"Icon":1400114,"UseLevel":0,"u_SourceID":[1],"SellPrice":480000,"Stack":0,"DropID":0,"u_GiftItem":[],"SkillID":0,"u_ComposeID":[],"u_AttributeID":[[7,1739],[11,100]],"RuneAttId":0,"u_Decompose":[[]],"HeroID":0,"UseID":0,"ProductID":0,"u_HangupTime":[],"s_TypeDesc":"Hats","s_UseDesc":"Bonus Stats","HandbookDisplay":0,"s_RuneDisplay":"TBD","u_SkinID":[],"Twinkle":1,"u_DesId":[],"TotemID":0,"CardId":0,"equipnum":1},
  "1400115": {"s_Name":"Hero Hat","s_Describe":"True heroes are always remembered, regardless of whether they were pirates or not.","Quality":5,"Star":4,"HeroRace":0,"ItemEffect":105,"ItemType":4001,"ButtonType":1,"Sequence":57,"Icon":1400115,"UseLevel":0,"u_SourceID":[1],"SellPrice":800000,"Stack":0,"DropID":0,"u_GiftItem":[],"SkillID":0,"u_ComposeID":[],"u_AttributeID":[[7,2002],[11,200]],"RuneAttId":0,"u_Decompose":[[]],"HeroID":0,"UseID":0,"ProductID":0,"u_HangupTime":[],"s_TypeDesc":"Hats","s_UseDesc":"Bonus Stats","HandbookDisplay":0,"s_RuneDisplay":"TBD","u_SkinID":[],"Twinkle":1,"u_DesId":[],"TotemID":0,"CardId":0,"equipnum":1},
  "1400116": {"s_Name":"Epic Hat","s_Describe":"The Roger Pirates made their mark in history by conquering the Grand Line.","Quality":5,"Star":5,"HeroRace":0,"ItemEffect":105,"ItemType":4001,"ButtonType":1,"Sequence":61,"Icon":1400116,"UseLevel":0,"u_SourceID":[1],"SellPrice":1330000,"Stack":0,"DropID":0,"u_GiftItem":[],"SkillID":0,"u_ComposeID":[],"u_AttributeID":[[7,3248],[11,400]],"RuneAttId":0,"u_Decompose":[[]],"HeroID":0,"UseID":0,"ProductID":0,"u_HangupTime":[],"s_TypeDesc":"Hats","s_UseDesc":"Bonus Stats","HandbookDisplay":0,"s_RuneDisplay":"TBD","u_SkinID":[],"Twinkle":1,"u_DesId":[],"TotemID":0,"CardId":0,"equipnum":1},
  "1400117": {"s_Name":"Legendary Hat","s_Describe":"In this world, I am a legend and the greatest pirate king.","Quality":6,"Star":6,"HeroRace":0,"ItemEffect":105,"ItemType":4001,"ButtonType":1,"Sequence":65,"Icon":1400117,"UseLevel":0,"u_SourceID":[1],"SellPrice":2215000,"Stack":0,"DropID":0,"u_GiftItem":[],"SkillID":0,"u_ComposeID":[],"u_AttributeID":[[7,4833],[11,500],[102,400]],"RuneAttId":0,"u_Decompose":[[]],"HeroID":0,"UseID":0,"ProductID":0,"u_HangupTime":[],"s_TypeDesc":"Hats","s_UseDesc":"Bonus Stats","HandbookDisplay":0,"s_RuneDisplay":"TBD","u_SkinID":[],"Twinkle":1,"u_DesId":[],"TotemID":0,"CardId":0,"equipnum":1},
  "1400201": {"s_Name":"Tattered Clothes","s_Describe":"The basic gear for overseas missions, though outdated, is practical.","Quality":0,"Star":1,"HeroRace":0,"ItemEffect":0,"ItemType":4003,"ButtonType":1,"Sequence":2,"Icon":1400201,"UseLevel":0,"u_SourceID":[1],"SellPrice":250,"Stack":0,"DropID":0,"u_GiftItem":[],"SkillID":0,"u_ComposeID":[],"u_AttributeID":[[6,326]],"RuneAttId":0,"u_Decompose":[[]],"HeroID":0,"UseID":0,"ProductID":0,"u_HangupTime":[],"s_TypeDesc":"Armor","s_UseDesc":"Bonus Stats","HandbookDisplay":0,"s_RuneDisplay":"TBD","u_SkinID":[],"Twinkle":0,"u_DesId":[],"TotemID":0,"CardId":0,"equipnum":2},
  "1400202": {"s_Name":"Sailor Clothes","s_Describe":"The primary duty of a sailor is to handle the ship's routine maintenance, which, though seemingly mundane, is actually crucial.","Quality":1,"Star":1,"HeroRace":0,"ItemEffect":0,"ItemType":4003,"ButtonType":1,"Sequence":6,"Icon":1400202,"UseLevel":0,"u_SourceID":[1],"SellPrice":500,"Stack":0,"DropID":0,"u_GiftItem":[],"SkillID":0,"u_ComposeID":[],"u_AttributeID":[[6,395]],"RuneAttId":0,"u_Decompose":[[]],"HeroID":0,"UseID":0,"ProductID":0,"u_HangupTime":[],"s_TypeDesc":"Armor","s_UseDesc":"Bonus Stats","HandbookDisplay":0,"s_RuneDisplay":"TBD","u_SkinID":[],"Twinkle":0,"u_DesId":[],"TotemID":0,"CardId":0,"equipnum":2},
  "1400203": {"s_Name":"Desert Clothes","s_Describe":"Tailored for the hot desert climate, the clothes can keep you from getting sunburnt.","Quality":2,"Star":1,"HeroRace":0,"ItemEffect":0,"ItemType":4003,"ButtonType":1,"Sequence":10,"Icon":1400203,"UseLevel":0,"u_SourceID":[1],"SellPrice":1000,"Stack":0,"DropID":0,"u_GiftItem":[],"SkillID":0,"u_ComposeID":[],"u_AttributeID":[[6,672]],"RuneAttId":0,"u_Decompose":[[]],"HeroID":0,"UseID":0,"ProductID":0,"u_HangupTime":[],"s_TypeDesc":"Armor","s_UseDesc":"Bonus Stats","HandbookDisplay":0,"s_RuneDisplay":"TBD","u_SkinID":[],"Twinkle":0,"u_DesId":[],"TotemID":0,"CardId":0,"equipnum":2},
  "1400204": {"s_Name":"Moos Clothes","s_Describe":"A garment made with superior materials that only the wealthy of Arabasta can afford.","Quality":2,"Star":2,"HeroRace":0,"ItemEffect":0,"ItemType":4003,"ButtonType":1,"Sequence":14,"Icon":1400204,"UseLevel":0,"u_SourceID":[1],"SellPrice":2000,"Stack":0,"DropID":0,"u_GiftItem":[],"SkillID":0,"u_ComposeID":[],"u_AttributeID":[[6,850]],"RuneAttId":0,"u_Decompose":[[]],"HeroID":0,"UseID":0,"ProductID":0,"u_HangupTime":[],"s_TypeDesc":"Armor","s_UseDesc":"Bonus Stats","HandbookDisplay":0,"s_RuneDisplay":"TBD","u_SkinID":[],"Twinkle":0,"u_DesId":[],"TotemID":0,"CardId":0,"equipnum":2},
  "1400205": {"s_Name":"Craftsman Clothes","s_Describe":"The efforts of the craftsmen are absolutely essential in enabling ships to sail further.","Quality":3,"Star":1,"HeroRace":0,"ItemEffect":0,"ItemType":4003,"ButtonType":1,"Sequence":18,"Icon":1400205,"UseLevel":0,"u_SourceID":[1],"SellPrice":4500,"Stack":0,"DropID":0,"u_GiftItem":[],"SkillID":0,"u_ComposeID":[],"u_AttributeID":[[6,1680]],"RuneAttId":0,"u_Decompose":[[]],"HeroID":0,"UseID":0,"ProductID":0,"u_HangupTime":[],"s_TypeDesc":"Armor","s_UseDesc":"Bonus Stats","HandbookDisplay":0,"s_RuneDisplay":"TBD","u_SkinID":[],"Twinkle":0,"u_DesId":[],"TotemID":0,"CardId":0,"equipnum":2},
  "1400206": {"s_Name":"Worker Clothes","s_Describe":"The Galley-La Company in Water 7 is rumored to have the best shipwrights in the world.","Quality":3,"Star":2,"HeroRace":0,"ItemEffect":0,"ItemType":4003,"ButtonType":1,"Sequence":22,"Icon":1400206,"UseLevel":0,"u_SourceID":[1],"SellPrice":7500,"Stack":0,"DropID":0,"u_GiftItem":[],"SkillID":0,"u_ComposeID":[],"u_AttributeID":[[6,2174]],"RuneAttId":0,"u_Decompose":[[]],"HeroID":0,"UseID":0,"ProductID":0,"u_HangupTime":[],"s_TypeDesc":"Armor","s_UseDesc":"Bonus Stats","HandbookDisplay":0,"s_RuneDisplay":"TBD","u_SkinID":[],"Twinkle":0,"u_DesId":[],"TotemID":0,"CardId":0,"equipnum":2},
  "1400207": {"s_Name":"Elite Clothes","s_Describe":"Only the cream of the crop deserves to wear this uniform.","Quality":3,"Star":3,"HeroRace":0,"ItemEffect":0,"ItemType":4003,"ButtonType":1,"Sequence":26,"Icon":1400207,"UseLevel":0,"u_SourceID":[1],"SellPrice":12500,"Stack":0,"DropID":0,"u_GiftItem":[],"SkillID":0,"u_ComposeID":[],"u_AttributeID":[[6,2668]],"RuneAttId":0,"u_Decompose":[[]],"HeroID":0,"UseID":0,"ProductID":0,"u_HangupTime":[],"s_TypeDesc":"Armor","s_UseDesc":"Bonus Stats","HandbookDisplay":0,"s_RuneDisplay":"TBD","u_SkinID":[],"Twinkle":0,"u_DesId":[],"TotemID":0,"CardId":0,"equipnum":2},
  "1400208": {"s_Name":"Mariner Clothes","s_Describe":"The most vital member on a ship is the navigator, who's responsible for the vessel's direction and safety.","Quality":4,"Star":1,"HeroRace":0,"ItemEffect":0,"ItemType":4003,"ButtonType":1,"Sequence":30,"Icon":1400208,"UseLevel":0,"u_SourceID":[1],"SellPrice":21500,"Stack":0,"DropID":0,"u_GiftItem":[],"SkillID":0,"u_ComposeID":[],"u_AttributeID":[[6,4101]],"RuneAttId":0,"u_Decompose":[[]],"HeroID":0,"UseID":0,"ProductID":0,"u_HangupTime":[],"s_TypeDesc":"Armor","s_UseDesc":"Bonus Stats","HandbookDisplay":0,"s_RuneDisplay":"TBD","u_SkinID":[],"Twinkle":0,"u_DesId":[],"TotemID":0,"CardId":0,"equipnum":2},
  "1400209": {"s_Name":"Pioneer Clothes","s_Describe":"Pioneers are the sharp swords on the battlefield, rapidly charging the enemy to split the battle zone.","Quality":4,"Star":2,"HeroRace":0,"ItemEffect":0,"ItemType":4003,"ButtonType":1,"Sequence":34,"Icon":1400209,"UseLevel":0,"u_SourceID":[1],"SellPrice":36500,"Stack":0,"DropID":0,"u_GiftItem":[],"SkillID":0,"u_ComposeID":[],"u_AttributeID":[[6,4991]],"RuneAttId":0,"u_Decompose":[[]],"HeroID":0,"UseID":0,"ProductID":0,"u_HangupTime":[],"s_TypeDesc":"Armor","s_UseDesc":"Bonus Stats","HandbookDisplay":0,"s_RuneDisplay":"TBD","u_SkinID":[],"Twinkle":0,"u_DesId":[],"TotemID":0,"CardId":0,"equipnum":2},
  "1400210": {"s_Name":"Escort Clothes","s_Describe":"Celestial Dragons are always accompanied by numerous marines and guards.","Quality":4,"Star":3,"HeroRace":0,"ItemEffect":0,"ItemType":4003,"ButtonType":1,"Sequence":38,"Icon":1400210,"UseLevel":0,"u_SourceID":[1],"SellPrice":62500,"Stack":0,"DropID":0,"u_GiftItem":[],"SkillID":0,"u_ComposeID":[],"u_AttributeID":[[6,5881]],"RuneAttId":0,"u_Decompose":[[]],"HeroID":0,"UseID":0,"ProductID":0,"u_HangupTime":[],"s_TypeDesc":"Armor","s_UseDesc":"Bonus Stats","HandbookDisplay":0,"s_RuneDisplay":"TBD","u_SkinID":[],"Twinkle":0,"u_DesId":[],"TotemID":0,"CardId":0,"equipnum":2},
  "1400211": {"s_Name":"Agent Clothes","s_Describe":"An agent organization trained by the World Government, involved in all sorts of clandestine operations.","Quality":4,"Star":4,"HeroRace":0,"ItemEffect":0,"ItemType":4003,"ButtonType":1,"Sequence":42,"Icon":1400211,"UseLevel":0,"u_SourceID":[1],"SellPrice":105000,"Stack":0,"DropID":0,"u_GiftItem":[],"SkillID":0,"u_ComposeID":[],"u_AttributeID":[[6,6720]],"RuneAttId":0,"u_Decompose":[[]],"HeroID":0,"UseID":0,"ProductID":0,"u_HangupTime":[],"s_TypeDesc":"Armor","s_UseDesc":"Bonus Stats","HandbookDisplay":0,"s_RuneDisplay":"TBD","u_SkinID":[],"Twinkle":0,"u_DesId":[],"TotemID":0,"CardId":0,"equipnum":2},
  "1400212": {"s_Name":"Gentleman Clothes","s_Describe":"Keeping his gentlemanly elegance and politeness at all times is Sanji's personal code of conduct.","Quality":5,"Star":1,"HeroRace":0,"ItemEffect":105,"ItemType":4003,"ButtonType":1,"Sequence":46,"Icon":1400212,"UseLevel":0,"u_SourceID":[1],"SellPrice":175000,"Stack":0,"DropID":0,"u_GiftItem":[],"SkillID":0,"u_ComposeID":[],"u_AttributeID":[[6,9043]],"RuneAttId":0,"u_Decompose":[[]],"HeroID":0,"UseID":0,"ProductID":0,"u_HangupTime":[],"s_TypeDesc":"Armor","s_UseDesc":"Bonus Stats","HandbookDisplay":0,"s_RuneDisplay":"TBD","u_SkinID":[],"Twinkle":1,"u_DesId":[],"TotemID":0,"CardId":0,"equipnum":2},
  "1400213": {"s_Name":"Artist Clothes","s_Describe":"Even in the Great Era of Piracy, people haven't stopped pursuing art.","Quality":5,"Star":2,"HeroRace":0,"ItemEffect":105,"ItemType":4003,"ButtonType":1,"Sequence":50,"Icon":1400213,"UseLevel":0,"u_SourceID":[1],"SellPrice":290000,"Stack":0,"DropID":0,"u_GiftItem":[],"SkillID":0,"u_ComposeID":[],"u_AttributeID":[[6,11069]],"RuneAttId":0,"u_Decompose":[[]],"HeroID":0,"UseID":0,"ProductID":0,"u_HangupTime":[],"s_TypeDesc":"Armor","s_UseDesc":"Bonus Stats","HandbookDisplay":0,"s_RuneDisplay":"TBD","u_SkinID":[],"Twinkle":1,"u_DesId":[],"TotemID":0,"CardId":0,"equipnum":2},
  "1400214": {"s_Name":"Authority Clothes","s_Describe":"The Celestial Dragons rule over the World Government, enjoying every perk under the sun.","Quality":5,"Star":3,"HeroRace":0,"ItemEffect":105,"ItemType":4003,"ButtonType":1,"Sequence":54,"Icon":1400214,"UseLevel":0,"u_SourceID":[1],"SellPrice":480000,"Stack":0,"DropID":0,"u_GiftItem":[],"SkillID":0,"u_ComposeID":[],"u_AttributeID":[[6,13046],[10,100]],"RuneAttId":0,"u_Decompose":[[]],"HeroID":0,"UseID":0,"ProductID":0,"u_HangupTime":[],"s_TypeDesc":"Armor","s_UseDesc":"Bonus Stats","HandbookDisplay":0,"s_RuneDisplay":"TBD","u_SkinID":[],"Twinkle":1,"u_DesId":[],"TotemID":0,"CardId":0,"equipnum":2},
  "1400215": {"s_Name":"Hero Clothes","s_Describe":"True heroes are always remembered, regardless of whether they were pirates or not.","Quality":5,"Star":4,"HeroRace":0,"ItemEffect":105,"ItemType":4003,"ButtonType":1,"Sequence":58,"Icon":1400215,"UseLevel":0,"u_SourceID":[1],"SellPrice":800000,"Stack":0,"DropID":0,"u_GiftItem":[],"SkillID":0,"u_ComposeID":[],"u_AttributeID":[[6,15022],[10,200]],"RuneAttId":0,"u_Decompose":[[]],"HeroID":0,"UseID":0,"ProductID":0,"u_HangupTime":[],"s_TypeDesc":"Armor","s_UseDesc":"Bonus Stats","HandbookDisplay":0,"s_RuneDisplay":"TBD","u_SkinID":[],"Twinkle":1,"u_DesId":[],"TotemID":0,"CardId":0,"equipnum":2},
  "1400216": {"s_Name":"Epic Clothes","s_Describe":"The Roger Pirates made their mark in history by conquering the Grand Line.","Quality":5,"Star":5,"HeroRace":0,"ItemEffect":105,"ItemType":4003,"ButtonType":1,"Sequence":62,"Icon":1400216,"UseLevel":0,"u_SourceID":[1],"SellPrice":1330000,"Stack":0,"DropID":0,"u_GiftItem":[],"SkillID":0,"u_ComposeID":[],"u_AttributeID":[[6,24361],[10,400]],"RuneAttId":0,"u_Decompose":[[]],"HeroID":0,"UseID":0,"ProductID":0,"u_HangupTime":[],"s_TypeDesc":"Armor","s_UseDesc":"Bonus Stats","HandbookDisplay":0,"s_RuneDisplay":"TBD","u_SkinID":[],"Twinkle":1,"u_DesId":[],"TotemID":0,"CardId":0,"equipnum":2},
  "1400217": {"s_Name":"Legendary Clothes","s_Describe":"In this world, I am a legend and the greatest pirate king.","Quality":6,"Star":6,"HeroRace":0,"ItemEffect":105,"ItemType":4003,"ButtonType":1,"Sequence":66,"Icon":1400217,"UseLevel":0,"u_SourceID":[1],"SellPrice":2215000,"Stack":0,"DropID":0,"u_GiftItem":[],"SkillID":0,"u_ComposeID":[],"u_AttributeID":[[6,36253],[10,500],[8,100]],"RuneAttId":0,"u_Decompose":[[]],"HeroID":0,"UseID":0,"ProductID":0,"u_HangupTime":[],"s_TypeDesc":"Armor","s_UseDesc":"Bonus Stats","HandbookDisplay":0,"s_RuneDisplay":"TBD","u_SkinID":[],"Twinkle":1,"u_DesId":[],"TotemID":0,"CardId":0,"equipnum":2},
  "1400301": {"s_Name":"Tattered Boots","s_Describe":"The basic gear for overseas missions, though outdated, is practical.","Quality":0,"Star":1,"HeroRace":0,"ItemEffect":0,"ItemType":4004,"ButtonType":1,"Sequence":3,"Icon":1400301,"UseLevel":0,"u_SourceID":[1],"SellPrice":250,"Stack":0,"DropID":0,"u_GiftItem":[],"SkillID":0,"u_ComposeID":[],"u_AttributeID":[[7,29]],"RuneAttId":0,"u_Decompose":[[]],"HeroID":0,"UseID":0,"ProductID":0,"u_HangupTime":[],"s_TypeDesc":"shoe","s_UseDesc":"Bonus Stats","HandbookDisplay":0,"s_RuneDisplay":"TBD","u_SkinID":[],"Twinkle":0,"u_DesId":[],"TotemID":0,"CardId":0,"equipnum":3},
  "1400302": {"s_Name":"Sailor Boots","s_Describe":"The primary duty of a sailor is to handle the ship's routine maintenance, which, though seemingly mundane, is actually crucial.","Quality":1,"Star":1,"HeroRace":0,"ItemEffect":0,"ItemType":4004,"ButtonType":1,"Sequence":7,"Icon":1400302,"UseLevel":0,"u_SourceID":[1],"SellPrice":500,"Stack":0,"DropID":0,"u_GiftItem":[],"SkillID":0,"u_ComposeID":[],"u_AttributeID":[[7,35]],"RuneAttId":0,"u_Decompose":[[]],"HeroID":0,"UseID":0,"ProductID":0,"u_HangupTime":[],"s_TypeDesc":"shoe","s_UseDesc":"Bonus Stats","HandbookDisplay":0,"s_RuneDisplay":"TBD","u_SkinID":[],"Twinkle":0,"u_DesId":[],"TotemID":0,"CardId":0,"equipnum":3},
  "1400303": {"s_Name":"Desert Boots","s_Describe":"Tailored for the hot desert climate, the clothes can keep you from getting sunburnt.","Quality":2,"Star":1,"HeroRace":0,"ItemEffect":0,"ItemType":4004,"ButtonType":1,"Sequence":11,"Icon":1400303,"UseLevel":0,"u_SourceID":[1],"SellPrice":1000,"Stack":0,"DropID":0,"u_GiftItem":[],"SkillID":0,"u_ComposeID":[],"u_AttributeID":[[7,60]],"RuneAttId":0,"u_Decompose":[[]],"HeroID":0,"UseID":0,"ProductID":0,"u_HangupTime":[],"s_TypeDesc":"shoe","s_UseDesc":"Bonus Stats","HandbookDisplay":0,"s_RuneDisplay":"TBD","u_SkinID":[],"Twinkle":0,"u_DesId":[],"TotemID":0,"CardId":0,"equipnum":3},
  "1400304": {"s_Name":"Moos Boots","s_Describe":"A garment made with superior materials that only the wealthy of Arabasta can afford.","Quality":2,"Star":2,"HeroRace":0,"ItemEffect":0,"ItemType":4004,"ButtonType":1,"Sequence":15,"Icon":1400304,"UseLevel":0,"u_SourceID":[1],"SellPrice":2000,"Stack":0,"DropID":0,"u_GiftItem":[],"SkillID":0,"u_ComposeID":[],"u_AttributeID":[[7,75]],"RuneAttId":0,"u_Decompose":[[]],"HeroID":0,"UseID":0,"ProductID":0,"u_HangupTime":[],"s_TypeDesc":"shoe","s_UseDesc":"Bonus Stats","HandbookDisplay":0,"s_RuneDisplay":"TBD","u_SkinID":[],"Twinkle":0,"u_DesId":[],"TotemID":0,"CardId":0,"equipnum":3},
  "1400305": {"s_Name":"Craftsman Shoes","s_Describe":"The efforts of the craftsmen are absolutely essential in enabling ships to sail further.","Quality":3,"Star":1,"HeroRace":0,"ItemEffect":0,"ItemType":4004,"ButtonType":1,"Sequence":19,"Icon":1400305,"UseLevel":0,"u_SourceID":[1],"SellPrice":4500,"Stack":0,"DropID":0,"u_GiftItem":[],"SkillID":0,"u_ComposeID":[],"u_AttributeID":[[7,149]],"RuneAttId":0,"u_Decompose":[[]],"HeroID":0,"UseID":0,"ProductID":0,"u_HangupTime":[],"s_TypeDesc":"shoe","s_UseDesc":"Bonus Stats","HandbookDisplay":0,"s_RuneDisplay":"TBD","u_SkinID":[],"Twinkle":0,"u_DesId":[],"TotemID":0,"CardId":0,"equipnum":3},
  "1400306": {"s_Name":"Worker Shoes","s_Describe":"The Galley-La Company in Water 7 is rumored to have the best shipwrights in the world.","Quality":3,"Star":2,"HeroRace":0,"ItemEffect":0,"ItemType":4004,"ButtonType":1,"Sequence":23,"Icon":1400306,"UseLevel":0,"u_SourceID":[1],"SellPrice":7500,"Stack":0,"DropID":0,"u_GiftItem":[],"SkillID":0,"u_ComposeID":[],"u_AttributeID":[[7,193]],"RuneAttId":0,"u_Decompose":[[]],"HeroID":0,"UseID":0,"ProductID":0,"u_HangupTime":[],"s_TypeDesc":"shoe","s_UseDesc":"Bonus Stats","HandbookDisplay":0,"s_RuneDisplay":"TBD","u_SkinID":[],"Twinkle":0,"u_DesId":[],"TotemID":0,"CardId":0,"equipnum":3},
  "1400307": {"s_Name":"Elite Shoes","s_Describe":"Only the cream of the crop deserves to wear this uniform.","Quality":3,"Star":3,"HeroRace":0,"ItemEffect":0,"ItemType":4004,"ButtonType":1,"Sequence":27,"Icon":1400307,"UseLevel":0,"u_SourceID":[1],"SellPrice":12500,"Stack":0,"DropID":0,"u_GiftItem":[],"SkillID":0,"u_ComposeID":[],"u_AttributeID":[[7,237]],"RuneAttId":0,"u_Decompose":[[]],"HeroID":0,"UseID":0,"ProductID":0,"u_HangupTime":[],"s_TypeDesc":"shoe","s_UseDesc":"Bonus Stats","HandbookDisplay":0,"s_RuneDisplay":"TBD","u_SkinID":[],"Twinkle":0,"u_DesId":[],"TotemID":0,"CardId":0,"equipnum":3},
  "1400308": {"s_Name":"Mariner Boots","s_Describe":"The most vital member on a ship is the navigator, who's responsible for the vessel's direction and safety.","Quality":4,"Star":1,"HeroRace":0,"ItemEffect":0,"ItemType":4004,"ButtonType":1,"Sequence":31,"Icon":1400308,"UseLevel":0,"u_SourceID":[1],"SellPrice":21500,"Stack":0,"DropID":0,"u_GiftItem":[],"SkillID":0,"u_ComposeID":[],"u_AttributeID":[[7,364]],"RuneAttId":0,"u_Decompose":[[]],"HeroID":0,"UseID":0,"ProductID":0,"u_HangupTime":[],"s_TypeDesc":"shoe","s_UseDesc":"Bonus Stats","HandbookDisplay":0,"s_RuneDisplay":"TBD","u_SkinID":[],"Twinkle":0,"u_DesId":[],"TotemID":0,"CardId":0,"equipnum":3},
  "1400309": {"s_Name":"Pioneer Boots","s_Describe":"Pioneers are the sharp swords on the battlefield, rapidly charging the enemy to split the battle zone.","Quality":4,"Star":2,"HeroRace":0,"ItemEffect":0,"ItemType":4004,"ButtonType":1,"Sequence":35,"Icon":1400309,"UseLevel":0,"u_SourceID":[1],"SellPrice":36500,"Stack":0,"DropID":0,"u_GiftItem":[],"SkillID":0,"u_ComposeID":[],"u_AttributeID":[[7,444]],"RuneAttId":0,"u_Decompose":[[]],"HeroID":0,"UseID":0,"ProductID":0,"u_HangupTime":[],"s_TypeDesc":"shoe","s_UseDesc":"Bonus Stats","HandbookDisplay":0,"s_RuneDisplay":"TBD","u_SkinID":[],"Twinkle":0,"u_DesId":[],"TotemID":0,"CardId":0,"equipnum":3},
  "1400310": {"s_Name":"Escort Boots","s_Describe":"Celestial Dragons are always accompanied by numerous marines and guards.","Quality":4,"Star":3,"HeroRace":0,"ItemEffect":0,"ItemType":4004,"ButtonType":1,"Sequence":39,"Icon":1400310,"UseLevel":0,"u_SourceID":[1],"SellPrice":62500,"Stack":0,"DropID":0,"u_GiftItem":[],"SkillID":0,"u_ComposeID":[],"u_AttributeID":[[7,523]],"RuneAttId":0,"u_Decompose":[[]],"HeroID":0,"UseID":0,"ProductID":0,"u_HangupTime":[],"s_TypeDesc":"shoe","s_UseDesc":"Bonus Stats","HandbookDisplay":0,"s_RuneDisplay":"TBD","u_SkinID":[],"Twinkle":0,"u_DesId":[],"TotemID":0,"CardId":0,"equipnum":3},
  "1400311": {"s_Name":"Agent Boots","s_Describe":"An agent organization trained by the World Government, involved in all sorts of clandestine operations.","Quality":4,"Star":4,"HeroRace":0,"ItemEffect":0,"ItemType":4004,"ButtonType":1,"Sequence":43,"Icon":1400311,"UseLevel":0,"u_SourceID":[1],"SellPrice":105000,"Stack":0,"DropID":0,"u_GiftItem":[],"SkillID":0,"u_ComposeID":[],"u_AttributeID":[[7,597]],"RuneAttId":0,"u_Decompose":[[]],"HeroID":0,"UseID":0,"ProductID":0,"u_HangupTime":[],"s_TypeDesc":"shoe","s_UseDesc":"Bonus Stats","HandbookDisplay":0,"s_RuneDisplay":"TBD","u_SkinID":[],"Twinkle":0,"u_DesId":[],"TotemID":0,"CardId":0,"equipnum":3},
  "1400312": {"s_Name":"Gentleman Boots","s_Describe":"Keeping his gentlemanly elegance and politeness at all times is Sanji's personal code of conduct.","Quality":5,"Star":1,"HeroRace":0,"ItemEffect":105,"ItemType":4004,"ButtonType":1,"Sequence":47,"Icon":1400312,"UseLevel":0,"u_SourceID":[1],"SellPrice":175000,"Stack":0,"DropID":0,"u_GiftItem":[],"SkillID":0,"u_ComposeID":[],"u_AttributeID":[[7,803]],"RuneAttId":0,"u_Decompose":[[]],"HeroID":0,"UseID":0,"ProductID":0,"u_HangupTime":[],"s_TypeDesc":"shoe","s_UseDesc":"Bonus Stats","HandbookDisplay":0,"s_RuneDisplay":"TBD","u_SkinID":[],"Twinkle":1,"u_DesId":[],"TotemID":0,"CardId":0,"equipnum":3},
  "1400313": {"s_Name":"Artist Boots","s_Describe":"Even in the Great Era of Piracy, people haven't stopped pursuing art.","Quality":5,"Star":2,"HeroRace":0,"ItemEffect":105,"ItemType":4004,"ButtonType":1,"Sequence":51,"Icon":1400313,"UseLevel":0,"u_SourceID":[1],"SellPrice":290000,"Stack":0,"DropID":0,"u_GiftItem":[],"SkillID":0,"u_ComposeID":[],"u_AttributeID":[[7,983]],"RuneAttId":0,"u_Decompose":[[]],"HeroID":0,"UseID":0,"ProductID":0,"u_HangupTime":[],"s_TypeDesc":"shoe","s_UseDesc":"Bonus Stats","HandbookDisplay":0,"s_RuneDisplay":"TBD","u_SkinID":[],"Twinkle":1,"u_DesId":[],"TotemID":0,"CardId":0,"equipnum":3},
  "1400314": {"s_Name":"Authority Boots","s_Describe":"The Celestial Dragons rule over the World Government, enjoying every perk under the sun.","Quality":5,"Star":3,"HeroRace":0,"ItemEffect":105,"ItemType":4004,"ButtonType":1,"Sequence":55,"Icon":1400314,"UseLevel":0,"u_SourceID":[1],"SellPrice":480000,"Stack":0,"DropID":0,"u_GiftItem":[],"SkillID":0,"u_ComposeID":[],"u_AttributeID":[[7,1159],[11,100]],"RuneAttId":0,"u_Decompose":[[]],"HeroID":0,"UseID":0,"ProductID":0,"u_HangupTime":[],"s_TypeDesc":"shoe","s_UseDesc":"Bonus Stats","HandbookDisplay":0,"s_RuneDisplay":"TBD","u_SkinID":[],"Twinkle":1,"u_DesId":[],"TotemID":0,"CardId":0,"equipnum":3},
  "1400315": {"s_Name":"Hero Boots","s_Describe":"True heroes are always remembered, regardless of whether they were pirates or not.","Quality":5,"Star":4,"HeroRace":0,"ItemEffect":105,"ItemType":4004,"ButtonType":1,"Sequence":59,"Icon":1400315,"UseLevel":0,"u_SourceID":[1],"SellPrice":800000,"Stack":0,"DropID":0,"u_GiftItem":[],"SkillID":0,"u_ComposeID":[],"u_AttributeID":[[7,1335],[11,200]],"RuneAttId":0,"u_Decompose":[[]],"HeroID":0,"UseID":0,"ProductID":0,"u_HangupTime":[],"s_TypeDesc":"shoe","s_UseDesc":"Bonus Stats","HandbookDisplay":0,"s_RuneDisplay":"TBD","u_SkinID":[],"Twinkle":1,"u_DesId":[],"TotemID":0,"CardId":0,"equipnum":3},
  "1400316": {"s_Name":"Epic Boots","s_Describe":"The Roger Pirates made their mark in history by conquering the Grand Line.","Quality":5,"Star":5,"HeroRace":0,"ItemEffect":105,"ItemType":4004,"ButtonType":1,"Sequence":63,"Icon":1400316,"UseLevel":0,"u_SourceID":[1],"SellPrice":1330000,"Stack":0,"DropID":0,"u_GiftItem":[],"SkillID":0,"u_ComposeID":[],"u_AttributeID":[[7,2165],[11,400]],"RuneAttId":0,"u_Decompose":[[]],"HeroID":0,"UseID":0,"ProductID":0,"u_HangupTime":[],"s_TypeDesc":"shoe","s_UseDesc":"Bonus Stats","HandbookDisplay":0,"s_RuneDisplay":"TBD","u_SkinID":[],"Twinkle":1,"u_DesId":[],"TotemID":0,"CardId":0,"equipnum":3},
  "1400317": {"s_Name":"Legendary Boots","s_Describe":"In this world, I am a legend and the greatest pirate king.","Quality":6,"Star":6,"HeroRace":0,"ItemEffect":105,"ItemType":4004,"ButtonType":1,"Sequence":67,"Icon":1400317,"UseLevel":0,"u_SourceID":[1],"SellPrice":2215000,"Stack":0,"DropID":0,"u_GiftItem":[],"SkillID":0,"u_ComposeID":[],"u_AttributeID":[[7,3222],[11,500],[106,800]],"RuneAttId":0,"u_Decompose":[[]],"HeroID":0,"UseID":0,"ProductID":0,"u_HangupTime":[],"s_TypeDesc":"shoe","s_UseDesc":"Bonus Stats","HandbookDisplay":0,"s_RuneDisplay":"TBD","u_SkinID":[],"Twinkle":1,"u_DesId":[],"TotemID":0,"CardId":0,"equipnum":3},
  "1400401": {"s_Name":"Tattered Compass","s_Describe":"The basic gear for overseas missions, though outdated, is practical.","Quality":0,"Star":1,"HeroRace":0,"ItemEffect":0,"ItemType":4002,"ButtonType":1,"Sequence":4,"Icon":1400401,"UseLevel":0,"u_SourceID":[1],"SellPrice":250,"Stack":0,"DropID":0,"u_GiftItem":[],"SkillID":0,"u_ComposeID":[],"u_AttributeID":[[6,218]],"RuneAttId":0,"u_Decompose":[[]],"HeroID":0,"UseID":0,"ProductID":0,"u_HangupTime":[],"s_TypeDesc":"Accessories","s_UseDesc":"Bonus Stats","HandbookDisplay":0,"s_RuneDisplay":"TBD","u_SkinID":[],"Twinkle":0,"u_DesId":[],"TotemID":0,"CardId":0,"equipnum":4},
  "1400402": {"s_Name":"Sailor Compass","s_Describe":"The primary duty of a sailor is to handle the ship's routine maintenance, which, though seemingly mundane, is actually crucial.","Quality":1,"Star":1,"HeroRace":0,"ItemEffect":0,"ItemType":4002,"ButtonType":1,"Sequence":8,"Icon":1400402,"UseLevel":0,"u_SourceID":[1],"SellPrice":500,"Stack":0,"DropID":0,"u_GiftItem":[],"SkillID":0,"u_ComposeID":[],"u_AttributeID":[[6,263]],"RuneAttId":0,"u_Decompose":[[]],"HeroID":0,"UseID":0,"ProductID":0,"u_HangupTime":[],"s_TypeDesc":"Accessories","s_UseDesc":"Bonus Stats","HandbookDisplay":0,"s_RuneDisplay":"TBD","u_SkinID":[],"Twinkle":0,"u_DesId":[],"TotemID":0,"CardId":0,"equipnum":4},
  "1400403": {"s_Name":"Desert Compass","s_Describe":"Tailored for the hot desert climate, the clothes can keep you from getting sunburnt.","Quality":2,"Star":1,"HeroRace":0,"ItemEffect":0,"ItemType":4002,"ButtonType":1,"Sequence":12,"Icon":1400403,"UseLevel":0,"u_SourceID":[1],"SellPrice":1000,"Stack":0,"DropID":0,"u_GiftItem":[],"SkillID":0,"u_ComposeID":[],"u_AttributeID":[[6,448]],"RuneAttId":0,"u_Decompose":[[]],"HeroID":0,"UseID":0,"ProductID":0,"u_HangupTime":[],"s_TypeDesc":"Accessories","s_UseDesc":"Bonus Stats","HandbookDisplay":0,"s_RuneDisplay":"TBD","u_SkinID":[],"Twinkle":0,"u_DesId":[],"TotemID":0,"CardId":0,"equipnum":4},
  "1400404": {"s_Name":"Moos Compass","s_Describe":"A garment made with superior materials that only the wealthy of Arabasta can afford.","Quality":2,"Star":2,"HeroRace":0,"ItemEffect":0,"ItemType":4002,"ButtonType":1,"Sequence":16,"Icon":1400404,"UseLevel":0,"u_SourceID":[1],"SellPrice":2000,"Stack":0,"DropID":0,"u_GiftItem":[],"SkillID":0,"u_ComposeID":[],"u_AttributeID":[[6,567]],"RuneAttId":0,"u_Decompose":[[]],"HeroID":0,"UseID":0,"ProductID":0,"u_HangupTime":[],"s_TypeDesc":"Accessories","s_UseDesc":"Bonus Stats","HandbookDisplay":0,"s_RuneDisplay":"TBD","u_SkinID":[],"Twinkle":0,"u_DesId":[],"TotemID":0,"CardId":0,"equipnum":4},
  "1400405": {"s_Name":"Craftsman Compass","s_Describe":"The efforts of the craftsmen are absolutely essential in enabling ships to sail further.","Quality":3,"Star":1,"HeroRace":0,"ItemEffect":0,"ItemType":4002,"ButtonType":1,"Sequence":20,"Icon":1400405,"UseLevel":0,"u_SourceID":[1],"SellPrice":4500,"Stack":0,"DropID":0,"u_GiftItem":[],"SkillID":0,"u_ComposeID":[],"u_AttributeID":[[6,1120]],"RuneAttId":0,"u_Decompose":[[]],"HeroID":0,"UseID":0,"ProductID":0,"u_HangupTime":[],"s_TypeDesc":"Accessories","s_UseDesc":"Bonus Stats","HandbookDisplay":0,"s_RuneDisplay":"TBD","u_SkinID":[],"Twinkle":0,"u_DesId":[],"TotemID":0,"CardId":0,"equipnum":4},
  "1400406": {"s_Name":"Worker Compass","s_Describe":"The Galley-La Company in Water 7 is rumored to have the best shipwrights in the world.","Quality":3,"Star":2,"HeroRace":0,"ItemEffect":0,"ItemType":4002,"ButtonType":1,"Sequence":24,"Icon":1400406,"UseLevel":0,"u_SourceID":[1],"SellPrice":7500,"Stack":0,"DropID":0,"u_GiftItem":[],"SkillID":0,"u_ComposeID":[],"u_AttributeID":[[6,1450]],"RuneAttId":0,"u_Decompose":[[]],"HeroID":0,"UseID":0,"ProductID":0,"u_HangupTime":[],"s_TypeDesc":"Accessories","s_UseDesc":"Bonus Stats","HandbookDisplay":0,"s_RuneDisplay":"TBD","u_SkinID":[],"Twinkle":0,"u_DesId":[],"TotemID":0,"CardId":0,"equipnum":4},
  "1400407": {"s_Name":"Elite Compass","s_Describe":"Only the cream of the crop deserves to wear this uniform.","Quality":3,"Star":3,"HeroRace":0,"ItemEffect":0,"ItemType":4002,"ButtonType":1,"Sequence":28,"Icon":1400407,"UseLevel":0,"u_SourceID":[1],"SellPrice":12500,"Stack":0,"DropID":0,"u_GiftItem":[],"SkillID":0,"u_ComposeID":[],"u_AttributeID":[[6,1779]],"RuneAttId":0,"u_Decompose":[[]],"HeroID":0,"UseID":0,"ProductID":0,"u_HangupTime":[],"s_TypeDesc":"Accessories","s_UseDesc":"Bonus Stats","HandbookDisplay":0,"s_RuneDisplay":"TBD","u_SkinID":[],"Twinkle":0,"u_DesId":[],"TotemID":0,"CardId":0,"equipnum":4},
  "1400408": {"s_Name":"Mariner Compass","s_Describe":"The most vital member on a ship is the navigator, who's responsible for the vessel's direction and safety.","Quality":4,"Star":1,"HeroRace":0,"ItemEffect":0,"ItemType":4002,"ButtonType":1,"Sequence":32,"Icon":1400408,"UseLevel":0,"u_SourceID":[1],"SellPrice":21500,"Stack":0,"DropID":0,"u_GiftItem":[],"SkillID":0,"u_ComposeID":[],"u_AttributeID":[[6,2735]],"RuneAttId":0,"u_Decompose":[[]],"HeroID":0,"UseID":0,"ProductID":0,"u_HangupTime":[],"s_TypeDesc":"Accessories","s_UseDesc":"Bonus Stats","HandbookDisplay":0,"s_RuneDisplay":"TBD","u_SkinID":[],"Twinkle":0,"u_DesId":[],"TotemID":0,"CardId":0,"equipnum":4},
  "1400409": {"s_Name":"Pioneer Compass","s_Describe":"Pioneers are the sharp swords on the battlefield, rapidly charging the enemy to split the battle zone.","Quality":4,"Star":2,"HeroRace":0,"ItemEffect":0,"ItemType":4002,"ButtonType":1,"Sequence":36,"Icon":1400409,"UseLevel":0,"u_SourceID":[1],"SellPrice":36500,"Stack":0,"DropID":0,"u_GiftItem":[],"SkillID":0,"u_ComposeID":[],"u_AttributeID":[[6,3327]],"RuneAttId":0,"u_Decompose":[[]],"HeroID":0,"UseID":0,"ProductID":0,"u_HangupTime":[],"s_TypeDesc":"Accessories","s_UseDesc":"Bonus Stats","HandbookDisplay":0,"s_RuneDisplay":"TBD","u_SkinID":[],"Twinkle":0,"u_DesId":[],"TotemID":0,"CardId":0,"equipnum":4},
  "1400410": {"s_Name":"Escort Compass","s_Describe":"Celestial Dragons are always accompanied by numerous marines and guards.","Quality":4,"Star":3,"HeroRace":0,"ItemEffect":0,"ItemType":4002,"ButtonType":1,"Sequence":40,"Icon":1400410,"UseLevel":0,"u_SourceID":[1],"SellPrice":62500,"Stack":0,"DropID":0,"u_GiftItem":[],"SkillID":0,"u_ComposeID":[],"u_AttributeID":[[6,3920]],"RuneAttId":0,"u_Decompose":[[]],"HeroID":0,"UseID":0,"ProductID":0,"u_HangupTime":[],"s_TypeDesc":"Accessories","s_UseDesc":"Bonus Stats","HandbookDisplay":0,"s_RuneDisplay":"TBD","u_SkinID":[],"Twinkle":0,"u_DesId":[],"TotemID":0,"CardId":0,"equipnum":4},
  "1400411": {"s_Name":"Agent Compass","s_Describe":"An agent organization trained by the World Government, involved in all sorts of clandestine operations.","Quality":4,"Star":4,"HeroRace":0,"ItemEffect":0,"ItemType":4002,"ButtonType":1,"Sequence":44,"Icon":1400411,"UseLevel":0,"u_SourceID":[1],"SellPrice":105000,"Stack":0,"DropID":0,"u_GiftItem":[],"SkillID":0,"u_ComposeID":[],"u_AttributeID":[[6,4480]],"RuneAttId":0,"u_Decompose":[[]],"HeroID":0,"UseID":0,"ProductID":0,"u_HangupTime":[],"s_TypeDesc":"Accessories","s_UseDesc":"Bonus Stats","HandbookDisplay":0,"s_RuneDisplay":"TBD","u_SkinID":[],"Twinkle":0,"u_DesId":[],"TotemID":0,"CardId":0,"equipnum":4},
  "1400412": {"s_Name":"Gentleman Compass","s_Describe":"Keeping his gentlemanly elegance and politeness at all times is Sanji's personal code of conduct.","Quality":5,"Star":1,"HeroRace":0,"ItemEffect":105,"ItemType":4002,"ButtonType":1,"Sequence":48,"Icon":1400412,"UseLevel":0,"u_SourceID":[1],"SellPrice":175000,"Stack":0,"DropID":0,"u_GiftItem":[],"SkillID":0,"u_ComposeID":[],"u_AttributeID":[[6,6028]],"RuneAttId":0,"u_Decompose":[[]],"HeroID":0,"UseID":0,"ProductID":0,"u_HangupTime":[],"s_TypeDesc":"Accessories","s_UseDesc":"Bonus Stats","HandbookDisplay":0,"s_RuneDisplay":"TBD","u_SkinID":[],"Twinkle":1,"u_DesId":[],"TotemID":0,"CardId":0,"equipnum":4},
  "1400413": {"s_Name":"Artist Compass","s_Describe":"Even in the Great Era of Piracy, people haven't stopped pursuing art.","Quality":5,"Star":2,"HeroRace":0,"ItemEffect":105,"ItemType":4002,"ButtonType":1,"Sequence":52,"Icon":1400413,"UseLevel":0,"u_SourceID":[1],"SellPrice":290000,"Stack":0,"DropID":0,"u_GiftItem":[],"SkillID":0,"u_ComposeID":[],"u_AttributeID":[[6,7380]],"RuneAttId":0,"u_Decompose":[[]],"HeroID":0,"UseID":0,"ProductID":0,"u_HangupTime":[],"s_TypeDesc":"Accessories","s_UseDesc":"Bonus Stats","HandbookDisplay":0,"s_RuneDisplay":"TBD","u_SkinID":[],"Twinkle":1,"u_DesId":[],"TotemID":0,"CardId":0,"equipnum":4},
  "1400414": {"s_Name":"Authority Compass","s_Describe":"The Celestial Dragons rule over the World Government, enjoying every perk under the sun.","Quality":5,"Star":3,"HeroRace":0,"ItemEffect":105,"ItemType":4002,"ButtonType":1,"Sequence":56,"Icon":1400414,"UseLevel":0,"u_SourceID":[1],"SellPrice":480000,"Stack":0,"DropID":0,"u_GiftItem":[],"SkillID":0,"u_ComposeID":[],"u_AttributeID":[[6,8697],[10,100]],"RuneAttId":0,"u_Decompose":[[]],"HeroID":0,"UseID":0,"ProductID":0,"u_HangupTime":[],"s_TypeDesc":"Accessories","s_UseDesc":"Bonus Stats","HandbookDisplay":0,"s_RuneDisplay":"TBD","u_SkinID":[],"Twinkle":1,"u_DesId":[],"TotemID":0,"CardId":0,"equipnum":4},
  "1400415": {"s_Name":"Hero Compass","s_Describe":"True heroes are always remembered, regardless of whether they were pirates or not.","Quality":5,"Star":4,"HeroRace":0,"ItemEffect":105,"ItemType":4002,"ButtonType":1,"Sequence":60,"Icon":1400415,"UseLevel":0,"u_SourceID":[1],"SellPrice":800000,"Stack":0,"DropID":0,"u_GiftItem":[],"SkillID":0,"u_ComposeID":[],"u_AttributeID":[[6,10015],[10,200]],"RuneAttId":0,"u_Decompose":[[]],"HeroID":0,"UseID":0,"ProductID":0,"u_HangupTime":[],"s_TypeDesc":"Accessories","s_UseDesc":"Bonus Stats","HandbookDisplay":0,"s_RuneDisplay":"TBD","u_SkinID":[],"Twinkle":1,"u_DesId":[],"TotemID":0,"CardId":0,"equipnum":4},
  "1400416": {"s_Name":"Epic Compass","s_Describe":"The Roger Pirates made their mark in history by conquering the Grand Line.","Quality":5,"Star":5,"HeroRace":0,"ItemEffect":105,"ItemType":4002,"ButtonType":1,"Sequence":64,"Icon":1400416,"UseLevel":0,"u_SourceID":[1],"SellPrice":1330000,"Stack":0,"DropID":0,"u_GiftItem":[],"SkillID":0,"u_ComposeID":[],"u_AttributeID":[[6,16241],[10,400]],"RuneAttId":0,"u_Decompose":[[]],"HeroID":0,"UseID":0,"ProductID":0,"u_HangupTime":[],"s_TypeDesc":"Accessories","s_UseDesc":"Bonus Stats","HandbookDisplay":0,"s_RuneDisplay":"TBD","u_SkinID":[],"Twinkle":1,"u_DesId":[],"TotemID":0,"CardId":0,"equipnum":4},
  "1400417": {"s_Name":"Legendary Compass","s_Describe":"In this world, I am a legend and the greatest pirate king.","Quality":6,"Star":6,"HeroRace":0,"ItemEffect":105,"ItemType":4002,"ButtonType":1,"Sequence":68,"Icon":1400417,"UseLevel":0,"u_SourceID":[1],"SellPrice":2215000,"Stack":0,"DropID":0,"u_GiftItem":[],"SkillID":0,"u_ComposeID":[],"u_AttributeID":[[6,24169],[10,500],[127,200]],"RuneAttId":0,"u_Decompose":[[]],"HeroID":0,"UseID":0,"ProductID":0,"u_HangupTime":[],"s_TypeDesc":"Accessories","s_UseDesc":"Bonus Stats","HandbookDisplay":0,"s_RuneDisplay":"TBD","u_SkinID":[],"Twinkle":1,"u_DesId":[],"TotemID":0,"CardId":0,"equipnum":4},
  "1499999": {"s_Name":"GM的武器","s_Describe":"GM武器","Quality":6,"Star":6,"HeroRace":0,"ItemEffect":0,"ItemType":4001,"ButtonType":1,"Sequence":1,"Icon":1400101,"UseLevel":0,"u_SourceID":[],"SellPrice":0,"Stack":0,"DropID":0,"u_GiftItem":[],"SkillID":0,"u_ComposeID":[],"u_AttributeID":[[7,9],[6,9]],"RuneAttId":0,"u_Decompose":[[]],"HeroID":0,"UseID":0,"ProductID":0,"u_HangupTime":[],"s_TypeDesc":"Dial","s_UseDesc":"Learn Tactic","HandbookDisplay":0,"s_RuneDisplay":"TBD","u_SkinID":[],"Twinkle":0,"u_DesId":[],"TotemID":0,"CardId":0,"equipnum":0}
}
~~~

### Chỉ số và điểm trang bị

| ID | s_Name | ItemType | Quality | Star | u_AttributeID | Điểm tính |
| --- | --- | --- | --- | --- | --- | --- |
| 1400101 | Tattered Headscarf | 4001 | 0 | 1 | [[7,44]] | 17 |
| 1400102 | Sailor Headscarf | 4001 | 1 | 1 | [[7,53]] | 21 |
| 1400103 | Desert Headscarf | 4001 | 2 | 1 | [[7,89]] | 35 |
| 1400104 | Moos Headscarf | 4001 | 2 | 2 | [[7,114]] | 45 |
| 1400105 | Craftsman Hat | 4001 | 3 | 1 | [[7,224]] | 89 |
| 1400106 | Worker Hat | 4001 | 3 | 2 | [[7,289]] | 115 |
| 1400107 | Elite Hat | 4001 | 3 | 3 | [[7,356]] | 142 |
| 1400108 | Mariner Hat | 4001 | 4 | 1 | [[7,547]] | 218 |
| 1400109 | Pioneer Hat | 4001 | 4 | 2 | [[7,665]] | 266 |
| 1400110 | Escort Hat | 4001 | 4 | 3 | [[7,784]] | 313 |
| 1400111 | Agent Hat | 4001 | 4 | 4 | [[7,896]] | 358 |
| 1400112 | Gentleman Hat | 4001 | 5 | 1 | [[7,1205]] | 482 |
| 1400113 | Artist Hat | 4001 | 5 | 2 | [[7,1475]] | 590 |
| 1400114 | Authority Hat | 4001 | 5 | 3 | [[7,1739],[11,100]] | 695 |
| 1400115 | Hero Hat | 4001 | 5 | 4 | [[7,2002],[11,200]] | 800 |
| 1400116 | Epic Hat | 4001 | 5 | 5 | [[7,3248],[11,400]] | 1299 |
| 1400117 | Legendary Hat | 4001 | 6 | 6 | [[7,4833],[11,500],[102,400]] | 1933 |
| 1400201 | Tattered Clothes | 4003 | 0 | 1 | [[6,326]] | 13 |
| 1400202 | Sailor Clothes | 4003 | 1 | 1 | [[6,395]] | 15 |
| 1400203 | Desert Clothes | 4003 | 2 | 1 | [[6,672]] | 26 |
| 1400204 | Moos Clothes | 4003 | 2 | 2 | [[6,850]] | 34 |
| 1400205 | Craftsman Clothes | 4003 | 3 | 1 | [[6,1680]] | 67 |
| 1400206 | Worker Clothes | 4003 | 3 | 2 | [[6,2174]] | 86 |
| 1400207 | Elite Clothes | 4003 | 3 | 3 | [[6,2668]] | 106 |
| 1400208 | Mariner Clothes | 4003 | 4 | 1 | [[6,4101]] | 164 |
| 1400209 | Pioneer Clothes | 4003 | 4 | 2 | [[6,4991]] | 199 |
| 1400210 | Escort Clothes | 4003 | 4 | 3 | [[6,5881]] | 235 |
| 1400211 | Agent Clothes | 4003 | 4 | 4 | [[6,6720]] | 268 |
| 1400212 | Gentleman Clothes | 4003 | 5 | 1 | [[6,9043]] | 361 |
| 1400213 | Artist Clothes | 4003 | 5 | 2 | [[6,11069]] | 442 |
| 1400214 | Authority Clothes | 4003 | 5 | 3 | [[6,13046],[10,100]] | 521 |
| 1400215 | Hero Clothes | 4003 | 5 | 4 | [[6,15022],[10,200]] | 600 |
| 1400216 | Epic Clothes | 4003 | 5 | 5 | [[6,24361],[10,400]] | 974 |
| 1400217 | Legendary Clothes | 4003 | 6 | 6 | [[6,36253],[10,500],[8,100]] | 1715 |
| 1400301 | Tattered Boots | 4004 | 0 | 1 | [[7,29]] | 11 |
| 1400302 | Sailor Boots | 4004 | 1 | 1 | [[7,35]] | 14 |
| 1400303 | Desert Boots | 4004 | 2 | 1 | [[7,60]] | 24 |
| 1400304 | Moos Boots | 4004 | 2 | 2 | [[7,75]] | 30 |
| 1400305 | Craftsman Shoes | 4004 | 3 | 1 | [[7,149]] | 59 |
| 1400306 | Worker Shoes | 4004 | 3 | 2 | [[7,193]] | 77 |
| 1400307 | Elite Shoes | 4004 | 3 | 3 | [[7,237]] | 94 |
| 1400308 | Mariner Boots | 4004 | 4 | 1 | [[7,364]] | 145 |
| 1400309 | Pioneer Boots | 4004 | 4 | 2 | [[7,444]] | 177 |
| 1400310 | Escort Boots | 4004 | 4 | 3 | [[7,523]] | 209 |
| 1400311 | Agent Boots | 4004 | 4 | 4 | [[7,597]] | 238 |
| 1400312 | Gentleman Boots | 4004 | 5 | 1 | [[7,803]] | 321 |
| 1400313 | Artist Boots | 4004 | 5 | 2 | [[7,983]] | 393 |
| 1400314 | Authority Boots | 4004 | 5 | 3 | [[7,1159],[11,100]] | 463 |
| 1400315 | Hero Boots | 4004 | 5 | 4 | [[7,1335],[11,200]] | 534 |
| 1400316 | Epic Boots | 4004 | 5 | 5 | [[7,2165],[11,400]] | 866 |
| 1400317 | Legendary Boots | 4004 | 6 | 6 | [[7,3222],[11,500],[106,800]] | 1288 |
| 1400401 | Tattered Compass | 4002 | 0 | 1 | [[6,218]] | 8 |
| 1400402 | Sailor Compass | 4002 | 1 | 1 | [[6,263]] | 10 |
| 1400403 | Desert Compass | 4002 | 2 | 1 | [[6,448]] | 17 |
| 1400404 | Moos Compass | 4002 | 2 | 2 | [[6,567]] | 22 |
| 1400405 | Craftsman Compass | 4002 | 3 | 1 | [[6,1120]] | 44 |
| 1400406 | Worker Compass | 4002 | 3 | 2 | [[6,1450]] | 58 |
| 1400407 | Elite Compass | 4002 | 3 | 3 | [[6,1779]] | 71 |
| 1400408 | Mariner Compass | 4002 | 4 | 1 | [[6,2735]] | 109 |
| 1400409 | Pioneer Compass | 4002 | 4 | 2 | [[6,3327]] | 133 |
| 1400410 | Escort Compass | 4002 | 4 | 3 | [[6,3920]] | 156 |
| 1400411 | Agent Compass | 4002 | 4 | 4 | [[6,4480]] | 179 |
| 1400412 | Gentleman Compass | 4002 | 5 | 1 | [[6,6028]] | 241 |
| 1400413 | Artist Compass | 4002 | 5 | 2 | [[6,7380]] | 295 |
| 1400414 | Authority Compass | 4002 | 5 | 3 | [[6,8697],[10,100]] | 347 |
| 1400415 | Hero Compass | 4002 | 5 | 4 | [[6,10015],[10,200]] | 400 |
| 1400416 | Epic Compass | 4002 | 5 | 5 | [[6,16241],[10,400]] | 649 |
| 1400417 | Legendary Compass | 4002 | 6 | 6 | [[6,24169],[10,500],[127,200]] | 1233 |
| 1499999 | GM的武器 | 4001 | 6 | 6 | [[7,9],[6,9]] | 3 |

### Đối chiếu ID công thức ghép

| ID đích | NeeditemId | Có trong TAB_Item |
| --- | --- | --- |
| 1400102 | 1400101 | Có / Có |
| 1400103 | 1400102 | Có / Có |
| 1400104 | 1400103 | Có / Có |
| 1400105 | 1400104 | Có / Có |
| 1400106 | 1400105 | Có / Có |
| 1400107 | 1400106 | Có / Có |
| 1400108 | 1400107 | Có / Có |
| 1400109 | 1400108 | Có / Có |
| 1400110 | 1400109 | Có / Có |
| 1400111 | 1400110 | Có / Có |
| 1400112 | 1400111 | Có / Có |
| 1400113 | 1400112 | Có / Có |
| 1400114 | 1400113 | Có / Có |
| 1400115 | 1400114 | Có / Có |
| 1400116 | 1400115 | Có / Có |
| 1400202 | 1400201 | Có / Có |
| 1400203 | 1400202 | Có / Có |
| 1400204 | 1400203 | Có / Có |
| 1400205 | 1400204 | Có / Có |
| 1400206 | 1400205 | Có / Có |
| 1400207 | 1400206 | Có / Có |
| 1400208 | 1400207 | Có / Có |
| 1400209 | 1400208 | Có / Có |
| 1400210 | 1400209 | Có / Có |
| 1400211 | 1400210 | Có / Có |
| 1400212 | 1400211 | Có / Có |
| 1400213 | 1400212 | Có / Có |
| 1400214 | 1400213 | Có / Có |
| 1400215 | 1400214 | Có / Có |
| 1400216 | 1400215 | Có / Có |
| 1400302 | 1400301 | Có / Có |
| 1400303 | 1400302 | Có / Có |
| 1400304 | 1400303 | Có / Có |
| 1400305 | 1400304 | Có / Có |
| 1400306 | 1400305 | Có / Có |
| 1400307 | 1400306 | Có / Có |
| 1400308 | 1400307 | Có / Có |
| 1400309 | 1400308 | Có / Có |
| 1400310 | 1400309 | Có / Có |
| 1400311 | 1400310 | Có / Có |
| 1400312 | 1400311 | Có / Có |
| 1400313 | 1400312 | Có / Có |
| 1400314 | 1400313 | Có / Có |
| 1400315 | 1400314 | Có / Có |
| 1400316 | 1400315 | Có / Có |
| 1400402 | 1400401 | Có / Có |
| 1400403 | 1400402 | Có / Có |
| 1400404 | 1400403 | Có / Có |
| 1400405 | 1400404 | Có / Có |
| 1400406 | 1400405 | Có / Có |
| 1400407 | 1400406 | Có / Có |
| 1400408 | 1400407 | Có / Có |
| 1400409 | 1400408 | Có / Có |
| 1400410 | 1400409 | Có / Có |
| 1400411 | 1400410 | Có / Có |
| 1400412 | 1400411 | Có / Có |
| 1400413 | 1400412 | Có / Có |
| 1400414 | 1400413 | Có / Có |
| 1400415 | 1400414 | Có / Có |
| 1400416 | 1400415 | Có / Có |
| 1400117 | 1400116 | Có / Có |
| 1400317 | 1400316 | Có / Có |
| 1400217 | 1400216 | Có / Có |
| 1400417 | 1400416 | Có / Có |

## Quy ước / suy ra

Công thức điểm theo [cơ chế OPCard](mechanics.md) là floor(Σ(giá trị thuộc tính × f_Score)) trên u_AttributeID. Trọng số lấy từ [bảng thuộc tính](attributes.md). Bảng tính điểm dùng mã thuộc tính gốc.

## Chưa xác nhận

Chính sách thu hồi, quy đổi hoặc giữ trang bị cũ (3001–3203) của người chơi cần chủ dự án duyệt khi triển khai.

## Đã chốt — 4 ô gốc, ghép, bộ (2026-12-02, Q20 B / Q21 có / Q22 có)

Theo `docs/gdd/handoff/2026-12-02-trang-bi-goc-ghep-bo.md`, chủ dự án duyệt 2026-12-02. Thay cho 3 ô vũ khí/giáp/phụ kiện (và 8 món dev 3001–3203, bị bỏ vì trùng mã vật phẩm gốc khác):

| Ô mới | ItemType | Chỉ số chính |
| --- | --- | --- |
| Mũ | 4001 | ATK |
| La bàn | 4002 | HP |
| Áo | 4003 | HP |
| Giày | 4004 | ATK |

- Mã món `14001xx`/`14002xx`/`14003xx`/`14004xx` (Mũ/Áo/Giày/La bàn), bậc `xx = 01–17`, tổng 68 món (không gồm 1401101–1401106, 1402101–1402401, 1499999).
- **Ghép:** `Type` trong `TAB_EquipComp` không phân biệt cách xử lý — `Type 1` và `Type 2` (công thức lên bậc 17) đều xử lý giống nhau: 3 món cùng mã (`NeeditemId`) + Vàng (`u_Consume`) → 1 món bậc kế (`ID`). Món đang mặc không được dùng làm nguyên liệu (phải tháo ra trước). Thiếu món hoặc thiếu Vàng → server từ chối, không trừ gì. Không làm ghép hàng loạt ở bản đầu.
- **Bộ** (diễn giải `u_Suite` trong `TAB_EquipSuite`, theo code client gốc `UITipsEquip`):
  1. Lấy các món tướng đang mặc đủ điều kiện: phẩm ≥ 4, hoặc phẩm 3 và sao 3.
  2. Xếp các món đủ điều kiện theo (phẩm, sao) giảm dần.
  3. Từ 2 món đủ điều kiện trở lên thì xét 3 mốc: mốc 2 món dùng dòng `TAB_EquipSuite` theo (phẩm, sao) của món thứ 2, áp phần tử 1 của `u_Suite`; mốc 3 món dùng món thứ 3, áp phần tử 2; mốc 4 món dùng món thứ 4, áp phần tử 3.
  4. `u_Suite` = `[số món, mã thuộc tính, giá trị]`; thuộc tính 10/11 là % HP/% ATK, giá trị chia 100 (1000 = 10%).
  5. Món có (phẩm, sao) không có dòng trong `TAB_EquipSuite` thì mốc đó không cộng chỉ số.
  6. Cách tính này lấy từ code giao diện gốc (chưa thấy code server gốc) — nếu sau phát hiện khác thì báo GD.

## So với bản hiện tại

| Hạng mục | Configs hiện tại | Dữ liệu gốc |
| --- | --- | --- |
| 3001 | {"id":3001,"name":"Rusty Cutlass","slot":"weapon","rarity":3,"stats":[{"attrId":2,"value":60}]} | Trùng số ID với Lucky Draw Blind Box (ItemType 3001). Chưa có trang bị gốc tương đương. |
| 3002 | {"id":3002,"name":"Tide Saber","slot":"weapon","rarity":4,"stats":[{"attrId":2,"value":140},{"attrId":101,"value":300}]} | Trùng số ID với Advanced Draw Blind Box (ItemType 3001). Chưa có trang bị gốc tương đương. |
| 3101 | {"id":3101,"name":"Leather Vest","slot":"armor","rarity":3,"stats":[{"attrId":1,"value":600},{"attrId":3,"value":30}]} | Trùng số ID với Invitation - Robin (ItemType 1001). Chưa có trang bị gốc tương đương. |
| 3102 | {"id":3102,"name":"Coral Plate","slot":"armor","rarity":4,"stats":[{"attrId":1,"value":1400},{"attrId":3,"value":70}]} | Trùng số ID với Past Memories (ItemType 1001). Chưa có trang bị gốc tương đương. |
| 3201 | {"id":3201,"name":"Sailor Charm","slot":"accessory","rarity":3,"stats":[{"attrId":4,"value":6}]} | Trùng số ID với tree planting (ItemType 4051). Chưa có trang bị gốc tương đương. |
| 3202 | {"id":3202,"name":"Storm Compass","slot":"accessory","rarity":4,"stats":[{"attrId":4,"value":10},{"attrId":102,"value":2000}]} | Trùng số ID với 次元令福袋 (ItemType 3001). Chưa có trang bị gốc tương đương. |
| 3003 | {"id":3003,"name":"Storm Cutlass","slot":"weapon","rarity":5,"stats":[{"attrId":2,"value":260},{"attrId":101,"value":500}]} | Trùng số ID với Custom 3 Faction Support (ItemType 3002). Chưa có trang bị gốc tương đương. |
| 3203 | {"id":3203,"name":"Mist Cloak","slot":"accessory","rarity":4,"stats":[{"attrId":4,"value":6},{"attrId":103,"value":1200}]} | Trùng số ID với 伏黑甚尔福袋 (ItemType 3001). Chưa có trang bị gốc tương đương. |
| Bộ và ghép | Không có trong equips.json | 11 dòng EquipSuite, 64 dòng EquipComp |
| Điểm | Chỉ số stats cộng vào tướng. Lực chiến tướng tính theo PowerWeight trong attributes.json. | Điểm từng món theo f_Score ở trên |
