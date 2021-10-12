define(['hbs!js/TeamMemberTask/TeamMemberTask'], function (Template) {
    var $ = Dom7;

    function render(params) {
        console.log("进入组员任务页面渲染....");
console.log(params.JFName);
console.log(params.Sameday);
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
   
        //将返回的容器html放在事件中
        $('.TeamMemberTask').html(Template({c1: c1, c2: c2, c3: c3,Sameday:params.Sameday,JFName:params.JFName}));

        bindEvents(params.bindings);
    }

    function bindEvents(bindings) {
        for (var i in bindings) {
            $(bindings[i].element).on(bindings[i].event, bindings[i].handler);
        }
    }

    return {
        render: render
    };
});