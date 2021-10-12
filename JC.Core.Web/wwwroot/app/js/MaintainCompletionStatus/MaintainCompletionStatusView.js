define(['hbs!js/MaintainCompletionStatus/MaintainCompletionStatus'], function (Template) {
    var $ = Dom7;


    function render(params) {
		console.log("__________________________________________");
        console.log("进入已完成维护单页面渲染....");
		console.log("当前登录用户...."+params.UserID);
		
        //将返回的容器html放在事件中
        $('.MaintainCompletionStatus').html(Template({ Sameday:params.Sameday,model: params,UserID:params.UserID}));

    }

    return {
        render: render
    };
});