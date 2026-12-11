# \# PROMPT\_LOG.md

# 

# \## Take-Home Assessment — AI-Collaborative Development

# 

# \*\*AI assistant:\*\* ChatGPT  

# \*\*Project:\*\* C# / ASP.NET Core backend and Vue frontend for intraday stock data

# 

# This log records the prompts from the project conversation in chronological order. Each entry includes the original prompt, the purpose of the prompt, and a summary of how the AI output was evaluated or used. The original assessment PDF was supplied with the first prompt and again when requesting this log.

# 

# \---

# 

# \## 1. Review and confirm the project requirements

# 

# \### Prompt

# 

# ```text

# I have been given an assignment to create a backend API using C# .NET that queries the Yahoo finance API for intraday stock data for a given ticker and performs a few operations on the data it receives back. I then need to build a front end in React, Angular, or Vue that allows a user to provide a stock ticker and then presents them the results of the above operation is a useful view. I am going to be asking you for help periodically, so in addition to my above description, I will be attaching the project spec. Review it and confirm understanding of the project requirements.

# ```

# 

# \*\*Attachment:\*\* `Take-Home Assessment.pdf`

# 

# \### Why I chose this prompt

# 

# I wanted to explain the assignment in my own words to chat and then provide the spec so it could read it as well and provide its own understanding. The instructions were straightforward, so we came to an immediate agreement.

# 

# \### What I kept, changed, or rejected, and why

# 

# N/A

# 

# \---

# 

# \## 2. Select a frontend framework

# 

# \### Prompt

# 

# ```text

# To begin, I don't have a very strong understanding of any of the three frameworks approved for use on the frontend. My frontend experience is limited primarily to HTML, CSS, and JavaScript. Which of the three frameworks should I use considering my experience and the minor complexity of the project?

# ```

# 

# \### Why I chose this prompt

# 

# I haven't used either of the listed frameworks, so from my perspective, they were all basically the same. I wanted to prompt chat with what I did know and have it point me in a direction that felt right for the level of complexity of this project.

# 

# \### What I kept, changed, or rejected, and why

# 

# N/A

# \---

# 

# \## 3. Establish the development approach

# 

# \### Prompt

# 

# ```text

# Great. I will begin working on the backend. I will review the resources and likely ask you to generate the lion share of the frontend when I am ready to plug into it.

# ```

# 

# \### Why I chose this prompt

# 

# Just conversation.

# 

# \### What I kept, changed, or rejected, and why

# 

# N/A

# \---

# 

# \## 4. Evaluate my proposed backend architecture against SOLID

# 

# \### Prompt

# 

# ```text

# Okay, I’ve designed the backend. I will have a controller call a yahoo finance client, which is an interface in case future users want to add other clients, which will make the call to the get the data and send it back. Then, the controller will call a reader/parser (also an interface for same as above) for the yahoo data to organize it likely into a collection of a common class that ships the data out in the way it needs to be presented. There will be a support class that provides math functions for all readers/parsers to use. Does this meet spec so far? Does it follow SOLID principles by your understanding?

# ```

# 

# \### Why I chose this prompt

# 

# I had independently designed the backend architecture and wanted to evaluate its compliance with the specification and SOLID principles before implementing it. 

# 

# \### What I kept, changed, or rejected, and why

# 

# It suggested that I should add an additional service layer to help increase the flexibility of the application. It made sense to me to implement this to make it easier to keep it source independent.

# 

# \---

# 

# \## 5. Confirm the service-layer decision and feedback scope

# 

# \### Prompt

# 

# ```text

# Stop adding praise regarding the prompt log. We will address that at the end. Thank you for all the feedback. I will add a service layer, it does make sense to actually go with the service layer cause it is consistent with the idea of swapping things out. I’ll begin implementing now.

# ```

# 

# \### Why I chose this prompt

# 

# Just chatter.

# 

# \### What I kept, changed, or rejected, and why

# 

# N/A

# 

# \---

# 

# \## 6. Understand the Yahoo Finance JSON response

# 

# \### Prompt

# 

# ```text

# Can you walk me through how to interpret the following JSON:

# 

# {"chart":{"result":\[{"meta":{"currency":"USD","symbol":"TSLA","exchangeName":"NMS","isCMEFuture":false,"fullExchangeName":"NasdaqGS","instrumentType":"EQUITY","firstTradeDate":1277818200,"regularMarketTime":1796936400,"hasPrePostMarketData":true,"gmtoffset":-18000,"timezone":"EST","exchangeTimezoneName":"America/New\_York","regularMarketPrice":347.87,"regularMarketChangePercent":-0.329,"fulldayPrice":345.79,"fulldayChange":-3.23,"fulldayChangePercent":-0.925,"fiftyTwoWeekHigh":498.83,"fiftyTwoWeekLow":297.38,"regularMarketDayHigh":362.45,"regularMarketDayLow":345.75,"regularMarketVolume":31957892,"longName":"Tesla, Inc.","shortName":"Tesla, Inc.","chartPreviousClose":349.02,"previousClose":349.02,"scale":3,"priceHint":2,"currentTradingPeriod":{"pre":{"timezone":"EST","start":1796893200,"end":1796913000,"gmtoffset":-18000},"regular":{"timezone":"EST","start":1796913000,"end":1796936400,"gmtoffset":-18000},"post":{"timezone":"EST","start":1796936400,"end":1796950800,"gmtoffset":-18000}},"tradingPeriods":\[\[{"timezone":"EST","start":1796913000,"end":1796936400,"gmtoffset":-18000}]],"dataGranularity":"15m","range":"1month","validRanges":\["1d","5d","1mo","3mo","6mo","1y","2y","5y","10y","ytd","max"]},"timestamp":\[1796913000,1796913900,1796914800,1796915700,1796916600,1796917500,1796918400,1796919300,1796920200,1796921100,1796922000,1796922900,1796923800,1796924700,1796925600,1796926500,1796927400,1796928300,1796929200,1796930100,1796931000,1796931900,1796932800,1796933700,1796934600,1796935500,1796936400],"indicators":{"quote":\[{"low":\[348.8599853515625,356.8599853515625,355.17498779296875,353.1300048828125,352.1807861328125,351.2799987792969,351.1700134277344,351.7301025390625,350.5799865722656,350.2699890136719,349.92999267578125,349.760009765625,350.0899963378906,349.593994140625,349.2300109863281,347.7052001953125,346.5115966796875,346.7101135253906,346.1400146484375,346.1099853515625,345.79998779296875,345.8399963378906,346.0,345.75048828125,346.1300048828125,347.07000732421875,347.8699951171875],"high":\[357.17999267578125,362.44989013671875,359.9356994628906,356.6650085449219,354.93341064453125,355.75,353.8599853515625,353.6000061035156,352.5508117675781,352.1600036621094,351.8800048828125,350.95001220703125,351.6300048828125,350.7900085449219,351.0,349.8800048828125,348.0,348.1000061035156,347.2799987792969,347.630615234375,347.3500061035156,346.6300048828125,347.0400085449219,346.6499938964844,348.489990234375,349.92999267578125,347.8699951171875],"open":\[349.3479919433594,357.0249938964844,359.2095947265625,356.6304931640625,354.5299987792969,354.69000244140625,351.3949890136719,353.3999938964844,352.260009765625,350.989990234375,351.1700134277344,349.8999938964844,350.42498779296875,350.1199951171875,349.6700134277344,349.375,347.8999938964844,347.44000244140625,346.8399963378906,346.1600036621094,346.8399963378906,345.8999938964844,346.239990234375,346.20001220703125,346.1300048828125,348.3800048828125,347.8699951171875],"close":\[356.9949951171875,359.8999938964844,356.6189880371094,354.5899963378906,354.7898864746094,351.3900146484375,353.4700927734375,352.1700134277344,351.0350036621094,351.25,349.95989990234375,350.3900146484375,350.1300048828125,349.93634033203125,349.32000732421875,347.9200134277344,347.3608093261719,346.885009765625,346.1499938964844,346.8699951171875,345.8399963378906,346.215087890625,346.19000244140625,346.1300048828125,348.223388671875,347.7799987792969,347.8699951171875],"volume":\[4679989,3012577,1917912,1330667,1231063,1041936,840626,540965,30383827,16374337,613074,458906,551698,447493,517028,655334,890533,656302,561968,626562,569139,445030,519110,600661,1311805,2286080,0]}]}}],"error":null}}

# ```

# 

# \### Why I chose this prompt

# 

# I didn't realize immediately how the timestamps were portrayed and I also just wanted to make sure that I was understanding what I was looking at. Determined at this point I just needed to extend the query range to 1mo and I'd have everything I needed/understand how to use it.

# 

# \### What I kept, changed, or rejected, and why

# 

# N/A

# \---

# 

# \## 7. Generate the Vue frontend and backend integration examples

# 

# \### Prompt

# 

# ```text

# Alright, I have created the backend in accordance to what we said earlier. I have all the services setup along with the yahoo parser and client. Please generate the files for the vue frontend, give me all instructions i need to follow to get it configured for my project, and the controller setup which I will configure to match my needs.

# ```

# 

# \### Why I chose this prompt

# 

# Once I had implemented the backend, I wanted AI assistance generating the frontend because I had limited experience with Vue. I needed a working starting point that could consume the backend's daily stock data contract. I didn't know if I needed any unique behavior for my controller to ensure this was working smoothly, so I asked for some examples just to be safe. 

# 

# \### What I kept, changed, or rejected, and why

# 

# I kept the majority of the front end it generated, but I tweaked the layout of the page and removed a lot of bloat that it auto generated to keep the view simple. I also added a lot of extra text. I liked the layout it had for error handling in the controller, so I kept it and adapted the rest of it to my more specific needs.

# 

# \*\*AI-generated artifact:\*\* `stock-vue-frontend.zip`

# 

# \---

# 

# \## 8. Evaluate redundant error handling and translate Yahoo Finance errors

# 

# \### Prompt

# 

# ```text

# Great, I had to make sure I had the proper packages installed and tweak some settings but I've got the frontend running. I am not sure I understand it the best, but ultimately I want to improve my error handling and make sure the frontend/backend are not redundantly handling errors. I see you have some stock validation in the frontend files. Can you explain that more? Also, it seems all of your errors are primed to receive error codes, but this problems that arise from the Yahoo Finance API isn't exactly related to standard HTTP codes. How would you advise joining the two?

# ```

# 

# \### Why I chose this prompt

# 

# After integrating the frontend, I wanted to understand the validation and error-handling logic that the AI included in the vue frontend and also to see how it might recommend handling some of the more situation specific scenarios and adapting them to HTTP response error codes.

# 

# \### What I kept, changed, or rejected, and why

# 

# I removed all of the validation within the front in beyond just making sure the person entered text and moved all of it to my backend because it felt more aligned with my goals.

# 

# \---

# 

# \## 9. Learn about ASP.NET Core Problem Details

# 

# \### Prompt

# 

# ```text

# Could you give me a little more detail on Problem() and Problem details? Trying to clean this up and make it more consistent and I have not used those often, but they seem they might help me clean up a lot quickly.

# ```

# 

# \### Why I chose this prompt

# 

# I don't use these often at my job, so I was just curious about some of the ins and outs about them.

# 

# \### What I kept, changed, or rejected, and why

# 

# Refactored some code based on what I learned.

# 

# \---

# 

# \## 10. Compile the project prompt log

# 

# \### Prompt

# 

# ```text

# Chat, I think we did it. Great. Now please take all the prompts I sent and create a PROMPT\_LOG.md file for me. I will edit it to add what I need to add.

# ```

# 

# \*\*Attachment:\*\* `Take-Home Assessment.pdf`

# 

# \### Why I chose this prompt

# 

# Figured it would be easier to have it write it all down for me rather than compile it by hand.

# 

# \### What I kept, changed, or rejected, and why

# 

# Removed a lot of extra text and added answers.

# \---

# 

# \## Manual changes made outside of AI

# 

# I designed the layout for the most part by myself and did a majority of the backend coding manually. At the points I mentioned above I made a few independent changes to my own code based on some research the AI assisted me in, but it was pretty minimal. I did cut a lot of fluff out of the frontend because it just wasn't necessary and crowded the page. I also redid the validation part there but otherwise kept it the same.



