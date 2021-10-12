define(['hbs!js/TeamMemberTaskList/TeamMemberTaskList'], function (Template) {
    var $ = Dom7;
    var Now = 0;
    var SameDay = 0;
    var Routine = 0;
																																																																																																															
    function render(params) {
        console.log("进入组员任务详情页面渲染....");
		console.log(params.TeamMemberTaskList);
		

        //将返回的容器html放在事件中
        $('.TeamMemberTaskList').html(Template({TeamMemberTaskList:params.TeamMemberTaskList}));

     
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