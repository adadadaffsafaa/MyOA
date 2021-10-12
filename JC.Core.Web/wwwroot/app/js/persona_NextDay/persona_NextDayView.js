define(['hbs!js/persona_NextDay/persona_NextDay'], function (Template) {
    var $ = Dom7;
    var Now = 0;
    var SameDay = 0;
    var Routine = 0;

    function render(params) {
        console.log("__________________________________________");
        console.log("进入次日任务页面渲染....");
        console.log("次日维护任务数量:" + params.jsonvalue);
        console.log("显示的成员:" + JSON.parse(params.list));

        var DDR;
        var biaoshi;//用于前端页面进行【关联人员显示】判断标识
        if (JSON.parse(params.list) != '当前用户无关联人员！') {
            DDR = JSON.parse(params.list);
            biaoshi = 0;
        }
        if (JSON.parse(params.list) == '当前用户无关联人员！') {

            DDR = JSON.parse(params.list);
            biaoshi = 1;
        }

        var c1 = "";
        var c2 = "";
        var c3 = "";
        var a = params.jsonvalue.replace("\"", "").replace("\"", "");//去掉双引号
        var strs = new Array(); //定义一数组 
        strs = a.split(","); //字符分割 
        for (i = 0; i < a.length; i++) {
            c1 = strs[0];
            c2 = strs[1];
            c3 = strs[2];
        }
        console.log("当前时间为:" + params.Sameday);
        //console.log("当前登录用户id:"+params.userId);
        //将返回的容器html放在事件中
        $('.persona_NextDay').html(Template({ c1: c1, c2: c2, c3: c3, Sameday: params.Sameday, List: DDR, biaoshi: biaoshi,userId:params.userId,AbnormalSum:params.AbnormalSum,CompletedMaintain:params.CompletedMaintain}));
    }


    return {
        render: render
    };
});