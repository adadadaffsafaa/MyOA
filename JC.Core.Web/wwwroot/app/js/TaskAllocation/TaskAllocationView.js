define(['hbs!js/TaskAllocation/TaskAllocation'], function (Template) {
    var $ = Dom7;
    var Now = 0;
    var SameDay = 0;
    var Routine = 0;

    function render(params) {
        console.log("进入任务分配首页页面渲染....");
		console.log("是否为技组长"+params.type);
		console.log("显示的区域"+params.JFAreaList);

        //将返回的容器html放在事件中
        $('.TaskAllocationIndex').html(Template({type:params.type,JFAreaList:params.JFAreaList}));

      
    }

    return {
        render: render
    };
});